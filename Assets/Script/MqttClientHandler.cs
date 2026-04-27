// MqttClientHandler.cs
using System.Text;
using System.Threading.Tasks;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Client.Options;
using UnityEngine;
using Newtonsoft.Json;
using MQTTnet.Protocol;

/// <summary>
/// MQTT客户端处理器
/// 负责连接Broker、订阅主题，并将收到的诊断数据转发给高亮系统。
/// </summary>
public class MqttClientHandler : MonoBehaviour
{
    [Header("MQTT 连接配置")]
    public string brokerAddress = "localhost";
    public int brokerPort = 1883;
    public string clientId = "UnityClient";
    public string topic = "factory/machine1/diagnostics";

    [Header("引用 - 请拖拽你的管理器")]
    public FaultHighlighter faultHighlighter; // 高亮控制器

    private IMqttClient _mqttClient;

    async void Start()
    {
        await ConnectToBroker();
    }


    /// <summary>
    /// 连接到 MQTT Broker 并订阅主题
    /// </summary>
    private async Task ConnectToBroker()
    {
        var factory = new MqttFactory();
        _mqttClient = factory.CreateMqttClient();

        //构建连接选项
        var options = new MqttClientOptionsBuilder()
            .WithTcpServer(brokerAddress, brokerPort)
            .WithClientId(clientId)
            .Build();

        //注册消息接收事件
        _mqttClient.UseApplicationMessageReceivedHandler(OnMessageReceived);

        await _mqttClient.ConnectAsync(options);

        if (_mqttClient.IsConnected)
        {
            Debug.Log($"[MQTT] ✅ 已连接到 {brokerAddress}:{brokerPort}");
            var filter = new MqttTopicFilter
            {
                Topic = topic,
                QualityOfServiceLevel = MqttQualityOfServiceLevel.AtMostOnce
            };
            await _mqttClient.SubscribeAsync(filter);
            Debug.Log($"[MQTT] ✅ 已订阅主题: {topic}");
        }
        else
        {
            Debug.LogError("[MQTT] ❌ 连接失败！");
        }
    }

    private void OnMessageReceived(MqttApplicationMessageReceivedEventArgs args)
    {
        string payload = Encoding.UTF8.GetString(args.ApplicationMessage.Payload);
        Debug.Log($"[MQTT] 📥 收到消息: {payload}");

        // 调度到主线程处理
        MainThreadDispatcher.Execute(() =>
        {
            ProcessReceivedData(payload);
        });
    }

    private void ProcessReceivedData(string jsonPayload)
    {
        try
        {
            DiagnosticData data = JsonConvert.DeserializeObject<DiagnosticData>(jsonPayload);
            if (data == null) return;

            if (faultHighlighter == null)
            {
                Debug.LogWarning("[MQTT] FaultHighlighter 未赋值");
                return;
            }

            // 驱动高亮逻辑
            switch (data.fault.ToLower())
            {
                case "normal":
                    //faultHighlighter.HighlightGreen(data.part);
                    break;
                case "warning":
                    faultHighlighter.HighlightYellow(data.part);
                    break;
                case "critical":
                    faultHighlighter.HighlightRed(data.part);
                    break;
                default:
                    Debug.LogWarning($"未知故障标签: {data.fault}");
                    break;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[MQTT] JSON解析失败: {e.Message}\n原始数据: {jsonPayload}");
        }
    }

    private void OnDestroy()
    {
        if (_mqttClient != null && _mqttClient.IsConnected)
        {
            _mqttClient.DisconnectAsync().Wait();
            Debug.Log("[MQTT] 已断开连接");
        }
    }
}