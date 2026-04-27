using UnityEngine;

public class UIPanelManager : MonoBehaviour
{
    // 引用你的按钮面板
    public GameObject buttonPanel;

    // 引用你的信息面板管理器
    public PartInfoManager partInfoManager;

    void Start()
    {
        // 确保开始时按钮面板是激活的，信息面板是隐藏的
        if (buttonPanel != null)
            buttonPanel.SetActive(true);
        if (partInfoManager != null)
            partInfoManager.HideAllPanels();
    }

    /// <summary>
    /// 当某个部件按钮被点击时调用
    /// </summary>
    /// <param name="partName">被点击的部件名称</param>
    public void OnPartButtonClicked(string partName)
    {
        if (buttonPanel != null)
        {
            // 1. 隐藏整个按钮面板
            buttonPanel.SetActive(false);
        }

        if (partInfoManager != null)
        {
            // 2. 显示对应的信息面板
            partInfoManager.ShowPanel(partName);
        }
    }

    /// <summary>
    /// 当信息面板的“返回”按钮被点击时调用
    /// </summary>
    public void OnReturnButtonClicked()
    {
        if (partInfoManager != null)
        {
            // 1. 隐藏当前激活的信息面板
            partInfoManager.HideCurrentPanel();
        }

        if (buttonPanel != null)
        {
            // 2. 重新显示按钮面板
            buttonPanel.SetActive(true);
        }
    }
}