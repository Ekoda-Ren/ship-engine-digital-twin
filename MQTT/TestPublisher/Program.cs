using System;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Client.Options;
using Newtonsoft.Json; // 别忘了安装 Newtonsoft.Json 包

// 引用您在Unity中定义的数据模型
public class DiagnosticData
{
    public string part { get; set; }
    public float rpm { get; set; }
    public float temp { get; set; }
    public string fault { get; set; }
}

namespace TestPublisher
{
    class Program
    {
        private const string BROKER_ADDRESS = "localhost";
        private const int BROKER_PORT = 1883;
        private const string TOPIC = "factory/machine1/diagnostics"; // 必须与Unity中一致

        static async Task Main(string[] args)
        {
            Console.WriteLine("📤 正在启动测试发布者...");

            var factory = new MqttFactory();
            var mqttClient = factory.CreateMqttClient();

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer(BROKER_ADDRESS, BROKER_PORT)
                .WithClientId("TestPublisher_CSharp")
                .Build();

            await mqttClient.ConnectAsync(options);
            Console.WriteLine("✅ 已连接到Broker");

            Random random = new Random();
            string[] parts = { "Flywheel", "Gearbox", "Piston", "Crankshaft" };
            string[] faults = { "Normal", "Warning", "Critical" };

            try
            {
                while (true)
                {
                    // 生成模拟数据
                    var data = new DiagnosticData
                    {
                        part = parts[random.Next(parts.Length)],
                        rpm = (float)(random.NextDouble() * 2500 + 500),
                        temp = (float)(random.NextDouble() * 100 + 20),
                        fault = faults[random.Next(faults.Length)]
                    };

                    string jsonPayload = JsonConvert.SerializeObject(data);
                    var message = new MqttApplicationMessageBuilder()
                        .WithTopic(TOPIC)
                        .WithPayload(Encoding.UTF8.GetBytes(jsonPayload))
                        .Build();

                    await mqttClient.PublishAsync(message);
                    Console.WriteLine($"📤 发送: {jsonPayload}");

                    Thread.Sleep(2000); // 每2秒发送一次
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ 发布时出错: {ex.Message}");
            }
            finally
            {
                await mqttClient.DisconnectAsync();
                Console.WriteLine("🛑 发布者已断开连接");
            }
        }
    }
}