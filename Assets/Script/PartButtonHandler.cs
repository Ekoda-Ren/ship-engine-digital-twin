using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PartButtonHandler : MonoBehaviour
{
    public string partName; // 部件名称
    public FaultHighlighter faultHighlighter;
    public UIPanelManager uiPanelManager;
    public PartInfoManager partInfoManager;
    private IFaultDiagnosisService _diagnosisService;

    //按钮背景 Tint 颜色配置
    private Color normalTint = new Color(1f, 0.9f, 0.4f);   
    private Color warningTint = Color.white;                
    private Color criticalTint = new Color(1f, 0.078f, 0.157f);

    private Image _image;

    void Start()
    {
        _image = GetComponent<Image>();
        if (_image == null)
        {
            Debug.LogError("PartButtonHandler: 缺少 Image 组件！", this);
            return;
        }

        //启动时从本地缓存恢复状态
        if (FaultPersistenceManager.Instance != null &&
        FaultPersistenceManager.Instance.TryGetCachedFaultState(partName, out var cachedState))
        {
            // 应用历史状态
            SetFaultLevel(cachedState.level);
            Debug.Log($"[PartButtonHandler] 成功从本地恢复部件 '{partName}' 的状态: {cachedState.level}");
        }
        else
        {
            // 没有历史状态，默认为Normal
            _image.color = normalTint;
        }

        // 尝试获取故障诊断服务
        _diagnosisService = FindObjectOfType<FaultDiagnosisService>();
        if (_diagnosisService == null)
        {
            Debug.LogError("[PartButtonHandler] 未找到 FaultDiagnosisService!");
        }

        var button = GetComponent<Button>();
        if (button != null) button.onClick.AddListener(OnClick);
    }

    void OnClick()
    {
        // 检查是否已有激活面板
        if (uiPanelManager != null && uiPanelManager.partInfoManager.HasActivePanel)
        {
            Debug.Log($"[PartButtonHandler] 面板已打开，忽略对 {partName} 的操作。");
            return;
        }

        // 检查必要引用 ---
        if (faultHighlighter == null || _diagnosisService == null || partInfoManager == null)
        {
            Debug.LogError($"[PartButtonHandler] 缺少必要的引用: " +
                           $"FaultHighlighter={faultHighlighter != null}, " +
                           $"DiagnosisService={_diagnosisService != null}, " +
                           $"PartInfoManager={partInfoManager != null}");
            return;
        }

        // 查询当前故障等级
        FaultHighlighter.FaultLevel currentLevel = faultHighlighter.GetFaultLevel(partName);

        // 根据真实等级进行高亮 ---
        switch (currentLevel)
        {
            case FaultHighlighter.FaultLevel.Normal:
                faultHighlighter.ResetToGray(partName); 
                break;
            case FaultHighlighter.FaultLevel.Warning:
                faultHighlighter.HighlightYellow(partName);
                break;
            case FaultHighlighter.FaultLevel.Critical:
                faultHighlighter.HighlightRed(partName);
                break;
        }
        faultHighlighter.HideAllExcept(partName);

        // 获取诊断信息并更新UI ---
        var faultInfo = _diagnosisService.GetFaultInfo(partName);
        partInfoManager.UpdatePanelContent(faultInfo);

        // 通知 UIPanelManager 处理UI切换
        if (uiPanelManager != null)
        {
            uiPanelManager.OnPartButtonClicked(partName);
        }
    }

    // 供 MqttClientHandler 调用，更新按钮颜色
    public void SetFaultLevel(FaultHighlighter.FaultLevel level)
    {
        if (_image == null) return;

        _image.color = level switch
        {
            FaultHighlighter.FaultLevel.Normal => normalTint,
            FaultHighlighter.FaultLevel.Warning => warningTint,
            FaultHighlighter.FaultLevel.Critical => criticalTint,
            _ => normalTint
        };
    }

}