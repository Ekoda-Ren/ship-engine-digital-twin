using System;
using System.Threading.Tasks;
using MQTTnet;
using MQTTnet.Server;

namespace SimpleMqttBroker
{
    class Program
    {
        // 定义与Unity客户端相同的端口
        private const int BROKER_PORT = 1883;

        static async Task Main(string[] args)
        {
            Console.WriteLine("🚀 正在启动简易MQTT Broker...");

            // 1. 创建一个MQTT服务器工厂
            var factory = new MqttFactory();

            // 2. 使用工厂创建一个MQTT服务器实例
            var mqttServer = factory.CreateMqttServer();

            // 3. 配置服务器选项
            var options = new MqttServerOptionsBuilder()
                .WithDefaultEndpointPort(BROKER_PORT) // 监听1883端口
                .WithConnectionValidator(OnNewConnection) // 可选：验证新连接
                .Build();

            // 4. 启动服务器
            await mqttServer.StartAsync(options);

            Console.WriteLine($"✅ MQTT Broker 已成功启动并监听端口: {BROKER_PORT}");
            Console.WriteLine("📥 等待客户端连接...\n");

            // 为了让服务器持续运行，我们让主线程在这里等待。
            // 按下任意键即可关闭服务器。
            Console.WriteLine("按任意键停止Broker...");
            Console.ReadKey();

            // 5. 停止服务器
            await mqttServer.StopAsync();
            Console.WriteLine("🛑 Broker已停止。");
        }

        /// <summary>
        /// （可选）当有新的客户端尝试连接时调用此方法。
        /// 这里我们简单地允许所有连接。
        /// </summary>
        private static void OnNewConnection(MqttConnectionValidatorContext context)
        {
            // 你可以在这里添加用户名/密码验证逻辑
            // 例如：if (context.Username != "admin" || context.Password != "123456") 
            //          context.ReasonCode = MqttConnectReasonCode.BadUserNameOrPassword;

            Console.WriteLine($"📥 新客户端连接: ClientId={context.ClientId}, Endpoint={context.Endpoint}");
            // 默认情况下，如果不对 context.ReasonCode 赋值，连接会被接受。
        }
    }
}