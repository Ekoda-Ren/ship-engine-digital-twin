using System;

/// <summary>
/// 从故障诊断系统通过MQTT接收到的数据模型。
/// </summary>
[Serializable]
public class DiagnosticData
{
    public string part;     // 部件名称，如 "Flywheel", "Gearbox"
    public float rpm;       // 转速 (RPM)
    public float temp;      // 温度 (摄氏度)
    public string fault;    // 故障标签: "Normal", "Warning", "Critical"
}