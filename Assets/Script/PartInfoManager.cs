using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PartInfoManager : MonoBehaviour
{
    // 存储所有信息面板预制体
    public GameObject infoPanelPrefab;
    // 存储所有按钮对应的面板实例
    private Dictionary<string, GameObject> panelDict = new Dictionary<string, GameObject>();
    // 高亮管理器
    public FaultHighlighter faultHighlighter;
    // 三种状态显示图案
    public Sprite normalSprite;   
    public Sprite warningSprite;  
    public Sprite criticalSprite; 

    void Start()
    {
        // 初始化字典
        InitializePanels();
    }

    // 初始化所有面板
    private void InitializePanels()
    {
        // 示例：添加气缸盖面板
        CreatePanel("CylinderSystem", "气缸系统", "温度：85°C\n压力：2.3MPa");
        CreatePanel("Flywheel", "飞轮", "转速：1200 RPM\n振动：正常");
        CreatePanel("ValveSystem", "阀门系统", "开度：75%\n状态：正常");
        CreatePanel("PistonRod", "活塞连杆", "行程：100mm\n磨损：0.1mm");
    }

    // 创建一个新面板
    private void CreatePanel(string partName, string title, string content)
    {
        GameObject panel = Instantiate(infoPanelPrefab);
        panel.name = $"InfoPanel_{partName}";
        // 关键：设置父物体，并重置本地坐标
        panel.transform.SetParent(transform, false); 

        // 获取 RectTransform
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero; // 居中
        rt.sizeDelta = new Vector2(300, 200); // 保持设定尺寸

        panel.SetActive(false);

        // 找到文本组件并赋值
        Text titleText = panel.transform.Find("Title").GetComponentInChildren<UnityEngine.UI.Text>();
        if (titleText != null)
            titleText.text = title;

        Text contentText = panel.transform.Find("Data").GetComponentInChildren<UnityEngine.UI.Text>();
        if (contentText != null)
            contentText.text = content;

        //找到Signal组件并设置初始状态
        Image signalImage = panel.transform.Find("Signal").GetComponent<Image>();
        if (signalImage != null)
        {
            // 初始设为绿色（正常）
            signalImage.sprite = normalSprite;
        }

        // 添加关闭按钮事件
        Button closeButton = panel.transform.Find("BackButton").GetComponent<Button>();
        if (closeButton != null)
        {
            // 关闭时同时恢复部件为灰色
            closeButton.onClick.AddListener(() =>
            {
                HidePanel(partName);
                // 调用高亮管理器恢复灰色
                if (faultHighlighter != null)
                {
                    faultHighlighter.ResetToGray(partName);
                }
                else
                {
                    Debug.LogWarning("[PartInfoManager] FaultHighlighter 未赋值，无法恢复灰色！");
                }
            });
        }
        // 存入字典
        panelDict[partName] = panel;
    }

    // 显示指定面板
    public void ShowPanel(string partName)
    {
        HideAllPanels();
        if (panelDict.TryGetValue(partName, out GameObject panel))
        {
            panel.SetActive(true);

            // 根据当前故障等级更新Signal图标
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
    }

    // 隐藏指定面板
    private void HidePanel(string partName)
    {
        if (panelDict.ContainsKey(partName))
        {
            panelDict[partName].SetActive(false);
        }
    }

    // 隐藏所有面板
    private void HideAllPanels()
    {
        foreach (var pair in panelDict)
        {
            pair.Value.SetActive(false);
        }
    }
}