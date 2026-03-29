using UnityEngine;
using UnityEngine.UI;

public class PartButtonHandler : MonoBehaviour
{
    public string partName; // 对应的部件名称
    public PartInfoManager infoManager; // 引用管理器

    void Start()
    {
        // 获取按钮组件
        Button button = GetComponent<Button>();
        if (button != null)
        {
            button.onClick.AddListener(OnClick);
        }
    }

    void OnClick()
    {
        if (infoManager != null)
        {
            infoManager.ShowPanel(partName);
        }
    }
}