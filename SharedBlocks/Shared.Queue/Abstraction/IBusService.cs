using System.Text.Json.Serialization;
using MassTransit;
using MassTransit.RetryPolicies;

namespace SharedBlocks.Shared.Queue.Abstraction
{
    public sealed class PublisherEventContent<TPayload> where TPayload : IPayload
    {
        public Guid EventId { get; init; } = Guid.NewGuid();
        public string EventType { get; init; } = typeof(TPayload).FullName ?? typeof(TPayload).Name;
        public TPayload Payload { get; private set; }
        public DateTime Timespan { get; init; } = DateTime.UtcNow;
        public Guid? CorrelationId { get; }

        public PublisherEventContent()
        {
            CorrelationId = HttpContextAccesorStatic.Accesor.HttpContext.Items["CorrelationId"] as Guid?;
        }
        [JsonConstructor]
        public PublisherEventContent(TPayload payload)
        {
            Payload = payload;
        }
    }
    public abstract  class IPayload
    {
        public int RetryCount { get; protected set; } = 0;
        public int Version { get; protected set; } = 1;
        public void AddRetryCount() => RetryCount++;
        public void AddVersion() => Version++;
    }
    public interface IBusService
    {
        Task SendMessageAsync<TPayload>(Action<PublisherEventContent<TPayload>> message,
        string queueName) where TPayload : IPayload, new();
        Task PublishMessageAsync<TPayload>(Action<PublisherEventContent<TPayload>> message)
        where TPayload : IPayload, new();
    }
    public class ExampleUserDeletedEvent : IPayload
    {
        public Guid Id { get; set; }
        public bool IsSoftDelete { get; set; } = false;
    }  
    public class BusService : IBusService
    {
        private readonly ISendEndpointProvider _sendEndpointProvider;
        private readonly IPublishEndpoint _publishEndpoint;

        public BusService(ISendEndpointProvider sendEndpointProvider,
        IPublishEndpoint publishEndpoint)
        {
            _sendEndpointProvider = sendEndpointProvider;
            _publishEndpoint = publishEndpoint;
        }
        public async Task SendMessageAsync<TPayload>(Action<PublisherEventContent<TPayload>> message,
        string queueName)
        where TPayload : IPayload, new()
        {
            var values = new PublisherEventContent<TPayload>(new TPayload());
            message(values);
            var send = await _sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{queueName}"));
            await send.Send(values);
        }
        public async Task SendMessageAsync(IPayload payload,string queueName) 
        {
            await (await _sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{queueName}")))
            .Send(new PublisherEventContent<IPayload>(payload));
        }
        public async Task PublishMessageAsync<TPayload>(Action<PublisherEventContent<TPayload>> message)
        where TPayload : IPayload, new()
        {
            var values = new PublisherEventContent<TPayload>(new TPayload());
            message(values);
            await _publishEndpoint.Publish(values);
        }
        public async Task PublishMessageAsync(IPayload payload) => await _publishEndpoint.Publish(
            new PublisherEventContent<IPayload>(payload)
        );
    }
}