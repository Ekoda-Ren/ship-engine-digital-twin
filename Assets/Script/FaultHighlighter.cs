using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class FaultHighlighter : MonoBehaviour
{
    //柴油机根物体
    public GameObject dieselEngineRoot;

    // 部件分组：每个逻辑名对应多个 GameObject
    public Dictionary<string, List<GameObject>> partGroups = new Dictionary<string, List<GameObject>>();

    // 材质引用
    public Material grayMaterial;      // 正常状态
    public Material yellowMaterial;    // 普通故障（常亮）
    public Material redMaterial;       // 严重故障（闪烁）

    // 闪烁控制
    private Dictionary<string, Coroutine> blinkCoroutines = new Dictionary<string, Coroutine>();

    public enum FaultLevel
    {
        Normal,
        Warning, // 普通故障 (黄色)
        Critical // 严重故障 (红色)
    }

    private Dictionary<string, FaultLevel> currentFaultLevels = new Dictionary<string, FaultLevel>();

    // 存储所有原始部件的引用，用于一键显示/隐藏
    private List<GameObject> allOriginalParts = new List<GameObject>();

    void Start()
    {
        InitializePartGroups();
        CacheAllOriginalParts(); // 缓存所有部件
        ResetAllToGray();
    }

    /// <summary>
    /// 初始化部件分组字典。
    /// 通过已赋值的 dieselEngineRoot 公共变量来查找其下的子部件。
    /// </summary>
    private void InitializePartGroups()
    {
        // --- 关键安全检查 ---
        if (dieselEngineRoot == null)
        {
            Debug.LogError("[FaultHighlighter] 柴油机根物体未赋值！请在Inspector中将柴油机模型拖拽到 'Diesel Engine Root' 字段。");
            return;
        }

        // 清空旧数据（防止重复初始化）
        partGroups.Clear();

        // 定义所有需要查找的部件名称
        string[] partNames = {
        "凸轮轴", "喷油器", "喷油泵", "增压器", "监控单元",
        "气阀", "水泵", "活塞销", "活塞", "外壳",
        "调速器", "轴瓦", "连杆", "齿轮油泵"
    };

        // 遍历每个部件名称，在柴油机根物体下进行查找
        foreach (string partName in partNames)
        {
            // 使用 Transform.Find 在根物体的子层级中精确查找
            Transform partTransform = dieselEngineRoot.transform.Find(partName);

            if (partTransform != null)
            {
                // 找到后，将其 GameObject 添加到分组字典中
                partGroups[partName] = new List<GameObject> { partTransform.gameObject };
                Debug.Log($"[FaultHighlighter] 成功找到部件: {partName}");
            }
            else
            {
                // 如果找不到，记录警告，方便排查
                Debug.LogWarning($"[FaultHighlighter] 在柴油机根物体下未找到名为 '{partName}' 的子部件。请检查模型层级结构。");
            }
        }

        ResetAllToGray();
    }

    // 设置材质（内部使用）
    private void SetMaterial(List<GameObject> objects, Material mat)
    {
        if (objects == null) return;
        foreach (var obj in objects)
        {
            if (obj == null) continue;
            Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
            foreach (Renderer r in renderers)
            {
                r.material = mat;
            }
        }
    }

    // 【普通故障】黄色常亮
    public void HighlightYellow(string groupName)
    {
        StopBlinking(groupName); // 停止可能的闪烁
        if (partGroups.TryGetValue(groupName, out var group))
        {
            SetMaterial(group, yellowMaterial);
            currentFaultLevels[groupName] = FaultLevel.Warning; // 更新状态
            Debug.Log($"[故障报告] 部件：{groupName} | 等级：普通 | 状态：黄色高亮已激活");
        }
    }

    // 【严重故障】启动红色闪烁
    public void HighlightRed(string groupName)
    {
        StopBlinking(groupName); // 先停止旧闪烁
        if (partGroups.TryGetValue(groupName, out var group))
        {
            // 启动新闪烁协程
            var coroutine = StartCoroutine(BlinkRoutine(group, redMaterial, grayMaterial, 0.5f));
            blinkCoroutines[groupName] = coroutine;
            currentFaultLevels[groupName] = FaultLevel.Critical; // 更新状态
            Debug.Log($"[故障报告] 部件：{groupName} | 等级：严重 | 状态：红色闪烁已启动");
        }
    }

    // 停止闪烁并恢复灰色
    public void ResetToGray(string groupName)
    {
        StopBlinking(groupName);
        if (partGroups.TryGetValue(groupName, out var group))
        {
            SetMaterial(group, grayMaterial);
            currentFaultLevels[groupName] = FaultLevel.Normal; // 更新状态
        }
    }

    // 重置所有为灰色
    public void ResetAllToGray()
    {
        foreach (var name in new List<string>(blinkCoroutines.Keys))
        {
            StopBlinking(name);
        }
        foreach (var kvp in partGroups)
        {
            SetMaterial(kvp.Value, grayMaterial);
            currentFaultLevels[kvp.Key] = FaultLevel.Normal; // 重置所有状态
        }
    }

    // 停止指定组的闪烁
    private void StopBlinking(string groupName)
    {
        if (blinkCoroutines.TryGetValue(groupName, out Coroutine co))
        {
            StopCoroutine(co);
            blinkCoroutines.Remove(groupName);
        }
    }

    // 闪烁协程：在 materialA 和 materialB 之间切换
    private IEnumerator BlinkRoutine(List<GameObject> objects, Material onMat, Material offMat, float interval)
    {
        bool isOn = true;
        while (true)
        {
            SetMaterial(objects, isOn ? onMat : offMat);
            isOn = !isOn;
            yield return new WaitForSeconds(interval);
        }
    }

    // 供外部查询当前故障等级的方法
    public FaultLevel GetFaultLevel(string groupName)
    {
        if (currentFaultLevels.TryGetValue(groupName, out FaultLevel level))
        {
            return level;
        }
        return FaultLevel.Normal; // 默认为正常
    }

    // 显隐控制逻辑

    /// <summary>
    /// 缓存场景中所有需要控制的原始部件（除了UI和相机等）。
    /// </summary>
    private void CacheAllOriginalParts()
    {
        allOriginalParts.Clear();
        // 直接从已初始化的 partGroups 中获取所有逻辑部件的根 GameObject
        foreach (var group in partGroups.Values)
        {
            // 假设每个分组只有一个根对象（根据您的初始化逻辑）
            if (group.Count > 0)
            {
                allOriginalParts.Add(group[0]);
            }
        }
        Debug.Log($"[FaultHighlighter] 已缓存 {allOriginalParts.Count} 个原始部件（逻辑根节点）。");
    }

    /// <summary>
    /// 隐藏除指定部件组外的所有其他部件。
    /// </summary>
    public void HideAllExcept(string groupName)
    {
        if (!partGroups.TryGetValue(groupName, out var targetGroup))
        {
            Debug.LogWarning($"[FaultHighlighter] 未找到部件组: {groupName}");
            return;
        }
        // 1. 先隐藏所有逻辑部件
        foreach (var part in allOriginalParts)
        {
            part.SetActive(false);
        }
        // 2. 再激活目标部件组
        foreach (var targetObj in targetGroup)
        {
            targetObj.SetActive(true);
        }
    }
    /// <summary>
    /// 显示所有被隐藏的原始部件。
    /// </summary>
    public void ShowAll()
    {
        foreach (var part in allOriginalParts)
        {
            part.SetActive(true);
        }
    }
}