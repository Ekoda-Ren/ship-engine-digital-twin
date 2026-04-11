// PartButtonHandler.cs (修改版)
using UnityEngine;
using UnityEngine.UI;

public class PartButtonHandler : MonoBehaviour
{
    public string partName; // 对应的部件名称
    public FaultHighlighter faultHighlighter; // 引用高亮管理器
    public UIPanelManager uiPanelManager; // 引用 UI面板管理器

    void Start()
    {
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnClick);
        }
    }

    void OnClick()
    {
        // 检查是否已有激活面板
        if (uiPanelManager != null && uiPanelManager.partInfoManager.HasActivePanel)
        {
            Debug.Log($"[PartButtonHandler] 面板已打开，忽略对 {partName} 的操作。");
            return;
        }

        if (faultHighlighter != null)
        {
            // 触发高亮
            faultHighlighter.HighlightRed(partName); // 或 HighlightYellow

            faultHighlighter.HideAllExcept(partName);
        }

        // 通知 UIPanelManager 处理UI切换 ---
        if (uiPanelManager != null)
        {
            uiPanelManager.OnPartButtonClicked(partName);
        }
    }
}