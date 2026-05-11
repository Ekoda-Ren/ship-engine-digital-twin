// 此脚本负责管理所有部件的故障信息面板，并与高亮系统联动。
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PartInfoManager : MonoBehaviour
{
    // --- Prefab & References ---
    public GameObject infoPanelPrefab; // 故障信息面板预制体
    public FaultHighlighter faultHighlighter; // 引用高亮管理器

    // --- Sprites for Signal ---
    public Sprite normalSprite;
    public Sprite warningSprite;
    public Sprite criticalSprite;

    // --- Panel Management ---
    public Dictionary<string, GameObject> panelDict = new Dictionary<string, GameObject>();
    private GameObject _currentActivePanel = null;

    public bool HasActivePanel => _currentActivePanel != null && _currentActivePanel.activeSelf;

    // --- Fault Info Data Structure ---
    [System.Serializable]
    public class FaultInfo
    {
        public string partName;
        public string phenomenon; // 故障现象
        public string impact;     // 故障影响
        public string cause;      // 故障成因
    }

    public List<FaultInfo> faultInfos = new List<FaultInfo>();

     void Start()
    {
        InitializePanels();
    }

    // 初始化所有面板
    private void InitializePanels()
    {
        Debug.Log($"[PartInfoManager] infoPanelPrefab: {infoPanelPrefab}");
        if (infoPanelPrefab == null)
        {
            Debug.LogError("[PartInfoManager] infoPanelPrefab 未在 Inspector 中赋值！");
            return;
        }
        if (faultHighlighter == null)
        {
            Debug.LogError("[PartInfoManager] FaultHighlighter 未赋值！");
            return;
        }

        // --- 创建一个固定的、通用的 FaultInfo 对象 ---
        FaultInfo fixedInfo = new FaultInfo
        {
            // partName 在创建面板时会被动态替换，此处可留空或写任意值
            partName = "",
            phenomenon = "设备运行时发出异常噪音，伴有轻微震动。",
            impact = "可能导致设备效率下降，长期运行会加剧磨损，缩短使用寿命。",
            cause = "部件连接处松动或内部润滑不足。"
        };
        // ----------------------------------------------

        // 从 FaultHighlighter 的 partGroups 字典中获取所有部件名称
        foreach (var partGroup in faultHighlighter.partGroups)
        {
            string actualPartName = partGroup.Key;

            // 使用固定的故障信息，但将部件名替换为当前遍历到的真实部件名
            FaultInfo infoForThisPart = new FaultInfo
            {
                partName = actualPartName,
                phenomenon = fixedInfo.phenomenon,
                impact = fixedInfo.impact,
                cause = fixedInfo.cause
            };

            CreatePanel(infoForThisPart);
        }

        //foreach (var info in faultInfos)
        //{
        //    CreatePanel(info);
        //}
    }

    // 创建一个新面板
    private void CreatePanel(FaultInfo info)
    {
        Debug.Log($"[PartInfoManager] 创建面板: {info.partName}");
        GameObject panel = Instantiate(infoPanelPrefab);
        panel.name = $"InfoPanel_{info.partName}";
        panel.transform.SetParent(transform, false);

        // --- 左对齐设置 ---
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 1f); // 左上角
        rt.anchorMax = new Vector2(0f, 1f); // 左上角
        rt.pivot = new Vector2(0f, 1f);     // 轴心在左上角
        rt.anchoredPosition = new Vector2(20f, -50f);


        panel.SetActive(false);

        //// --- 设置文本内容 ---
        panel.transform.Find("PartName").GetComponent<Text>().text = info.partName;
        panel.transform.Find("PhenomenonText").GetComponent<Text>().text = info.phenomenon;
        panel.transform.Find("ImpactText").GetComponent<Text>().text = info.impact;
        panel.transform.Find("CauseText").GetComponent<Text>().text = info.cause;

        // --- 设置信号图标 ---
        Image signalImage = panel.transform.Find("Signal").GetComponent<Image>();
        if (signalImage != null)
        {
            signalImage.sprite = normalSprite; // 初始设为绿色
        }

        // --- 绑定返回按钮 ---
        Button backButton = panel.transform.Find("BackButton").GetComponent<Button>();
        if (backButton != null)
        {
            backButton.onClick.AddListener(() =>
            {
                HideCurrentPanel();
                // 返回时，恢复所有部件显示，并重置高亮
                if (faultHighlighter != null)
                {
                    faultHighlighter.ShowAll();
                    faultHighlighter.ResetToGray(info.partName);
                }

                // --- 关键：通知 UIManager 切换回按钮面板 ---
                UIPanelManager manager = FindObjectOfType<UIPanelManager>();
                if (manager != null)
                {
                    manager.OnReturnButtonClicked();
                }
                else
                {
                    Debug.LogError("[PartInfoManager] 找不到 UIPanelManager!");
                }
                // -----------------------------------------------
            });
        }

        // --- 绑定刷新按钮 (接口预留) ---
        Button refreshButton = panel.transform.Find("RefreshButton").GetComponent<Button>();
        if (refreshButton != null)
        {
            refreshButton.onClick.AddListener(() =>
            {
                // TODO: 在这里实现重新从MQTT获取最新数据的逻辑
                Debug.Log($"[PartInfoManager] 刷新按钮被点击，准备重新获取 {info.partName} 的最新故障数据...");
                OnRefreshDataRequested?.Invoke(info.partName);
            });
        }

        // 存入字典
        panelDict[info.partName] = panel;
        Debug.Log($"[PartInfoManager] 创建面板成功: {info.partName}");
    }

    // 显示指定面板
    public void ShowPanel(string partName)
    {
        if (panelDict.TryGetValue(partName, out GameObject panel))
        {
            // 更新信号图标
            UpdateSignalIcon(panel, partName);
            panel.SetActive(true);
            _currentActivePanel = panel;
        }
    }

    // 隐藏当前激活的面板
    public void HideCurrentPanel()
    {
        if (_currentActivePanel != null)
        {
            _currentActivePanel.SetActive(false);
            _currentActivePanel = null;
        }
    }

    // 隐藏所有面板 (供外部调用，例如在场景加载时)
    public void HideAllPanels()
    {
        foreach (var pair in panelDict)
        {
            pair.Value.SetActive(false);
        }
        _currentActivePanel = null;
    }

    // 根据故障等级更新信号图标
    private void UpdateSignalIcon(GameObject panel, string partName)
    {
        Image signalImage = panel.transform.Find("Signal").GetComponent<Image>();
        if (signalImage != null && faultHighlighter != null)
        {
            FaultHighlighter.FaultLevel level = faultHighlighter.GetFaultLevel(partName);
            switch (level)
            {
                case FaultHighlighter.FaultLevel.Normal:
                    signalImage.sprite = normalSprite;
                    break;
                case FaultHighlighter.FaultLevel.Warning:
                    signalImage.sprite = warningSprite;
                    break;
                case FaultHighlighter.FaultLevel.Critical:
                    signalImage.sprite = criticalSprite;
                    break;
            }
        }
    }


    /// <summary>
    /// 根据传入的故障信息，更新指定部件的信息面板内容。
    /// </summary>
    /// <param name="newInfo">包含最新故障信息的数据对象</param>
    public void UpdatePanelContent(PartInfoManager.FaultInfo newInfo)
    {
        if (string.IsNullOrEmpty(newInfo.partName))
        {
            Debug.LogWarning("[PartInfoManager] 尝试更新面板，但部件名称为空。");
            return;
        }

        if (panelDict.TryGetValue(newInfo.partName, out GameObject panel))
        {
            // --- 集中在此处更新所有文本 ---
            panel.transform.Find("PartName").GetComponent<Text>().text = newInfo.partName;
            panel.transform.Find("PhenomenonText").GetComponent<Text>().text = newInfo.phenomenon;
            panel.transform.Find("ImpactText").GetComponent<Text>().text = newInfo.impact;
            panel.transform.Find("CauseText").GetComponent<Text>().text = newInfo.cause;

            Debug.Log($"[PartInfoManager] 成功更新面板内容: {newInfo.partName}");
        }
        else
        {
            Debug.LogError($"[PartInfoManager] 找不到名为 '{newInfo.partName}' 的信息面板。");
        }
    }

    // ====== 事件系统 (用于解耦) ======
    /// <summary>
    /// 当刷新按钮被点击时触发的事件。
    /// 你的 MQTT 接收脚本可以监听此事件，并在收到后更新UI。
    /// </summary>
    public System.Action<string> OnRefreshDataRequested;
}