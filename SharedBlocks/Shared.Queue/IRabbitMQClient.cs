using System.Text;
using RabbitMQ.Client.Events;

namespace SharedBlocks.Shared.Queue
{
    public interface IRabbitMQClient
    {
        Task PublishMessage<T>(EventEnlope<T> message,
        string queueName,
        string exchangeName = null);
        Task MessageDeclareAsync(string queue, bool durable, bool exclusive, bool autoDelete);
        Task ConsumeMessage<T>(Func<object, BasicDeliverEventArgs, Task> method,
        string queue = "");
    }
}