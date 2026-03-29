using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PartInfoManager : MonoBehaviour
{
    // 存储所有信息面板预制体
    public GameObject infoPanelPrefab;
    // 存储所有按钮对应的面板实例
    private Dictionary<string, GameObject> panelDict = new Dictionary<string, GameObject>();

    void Start()
    {
        // 初始化字典
        InitializePanels();
    }

    // 初始化所有面板
    private void InitializePanels()
    {
        // 示例：添加气缸盖面板
        CreatePanel("CylinderHead", "气缸盖", "温度：85°C\n压力：2.3MPa");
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
        panel.transform.SetParent(transform, false); // false 表示不保留世界坐标

        // 获取 RectTransform
        RectTransform rt = panel.GetComponent<RectTransform>();

        // 保留你预制体中的原始设置（锚点、轴心、尺寸）
        // 但强制将 anchoredPosition 设为 (0, 0) 以确保居中
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero; // 居中
        rt.sizeDelta = new Vector2(300, 200); // 保持你设定的尺寸

        panel.SetActive(false);

        // 找到文本组件并赋值
        Text titleText = panel.transform.Find("Title").GetComponentInChildren<UnityEngine.UI.Text>();
        if (titleText != null)
            titleText.text = title;

        Text contentText = panel.transform.Find("Data").GetComponentInChildren<UnityEngine.UI.Text>();
        if (contentText != null)
            contentText.text = content;

        // 添加关闭按钮事件
        Button closeButton = panel.transform.Find("BackButton").GetComponent<Button>();
        if (closeButton != null)
            closeButton.onClick.AddListener(() => HidePanel(partName));

        // 存入字典
        panelDict[partName] = panel;
    }

    // 显示指定面板
    public void ShowPanel(string partName)
    {
        HideAllPanels(); // 先隐藏其他面板
        if (panelDict.ContainsKey(partName))
        {
            panelDict[partName].SetActive(true);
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