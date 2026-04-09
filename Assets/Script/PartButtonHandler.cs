using UnityEngine;
using UnityEngine.UI;

public class PartButtonHandler : MonoBehaviour
{
    public string partName; // 对应的部件名称
    public FaultHighlighter faultHighlighter; // 引用高亮管理器
    public PartInfoManager partInfoManager; // 引用信息面板管理器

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
        if (partInfoManager != null && partInfoManager.HasActivePanel)
        {
            Debug.Log($"[PartButtonHandler] 面板已打开，忽略对 {partName} 的操作。");
            return; // 直接返回，不执行后续操作
        }
        if (faultHighlighter != null)
        {
            // 测试：点击按钮触发黄色高亮
            //faultHighlighter.HighlightYellow(partName);

            // 如果想模拟严重故障，可以改为：
             faultHighlighter.HighlightRed(partName);
        }

        if (partInfoManager != null)
        {
            // 打开对应信息面板
            partInfoManager.ShowPanel(partName);
        }
    }
}