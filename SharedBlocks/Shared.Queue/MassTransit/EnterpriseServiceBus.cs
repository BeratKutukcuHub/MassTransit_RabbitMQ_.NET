using System.Security.Claims;
using MassTransit;
using RabbitMQ.Client;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta;

namespace SharedBlocks.Shared.Queue.MassTransit
{
    public interface IEnterpriseServiceBus
    {
        Guid? GetUserId();
        Task Publish<TPub>(Action<TEventEnvelope<TPub>> tpub) where TPub : IPayload;
        Task Send(Guid Id, string Name, string Surname);
        Task RequestResponsePublish<TPayload>(Action<TRequest<TPayload>> request) where TPayload : IPayload;
    }
    // Amaç farklı servicelere geçmemize rağmen sağladığı abstraction sayesinde kullanılabilir.
    // Orneğin RabbitMQ yarın Kafka olabilir.
    // MassTransit buna ait bir frameworktür alternatifleri de vardır ama en popüleridir.
    public class EnterpriseServiceBus : IEnterpriseServiceBus
    {
        private readonly ISendEndpointProvider _sendEndpoint;
        private readonly IPublishEndpoint _publishEndpoint;
        public EnterpriseServiceBus(ISendEndpointProvider sendEndpoint, IPublishEndpoint publishEndpoint)
        {
            _sendEndpoint = sendEndpoint;
            _publishEndpoint = publishEndpoint;
        }

        public Guid? GetUserId()
        {
            string user = HttpContextAccesorStatic.Accesor?.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
            bool isGuid = Guid.TryParse(user, out Guid id);
            return isGuid ? id : null;
        }
        public async Task Publish<TPub>(Action<TEventEnvelope<TPub>> tpub) where TPub : IPayload
        {
            var message = new TEventEnvelope<TPub>();
            tpub(message);
            await _publishEndpoint.Publish(message);
        }

        public async Task RequestResponsePublish<TPayload>(Action<TRequest<TPayload>> request) where TPayload : IPayload
        {
            var message = new TRequest<TPayload>();
            message.Datas = new TEventEnvelope<TPayload>();
            request(message);
            if (message.Datas is null) throw new Exception("The message is null.");
            await _publishEndpoint.Publish(message);
        }

        public async Task Send(Guid Id, string Name, string Surname)
        {
            var endpoint = await _sendEndpoint.GetSendEndpoint(new Uri("queue:user"));
            await endpoint.Send(new TEventEnvelope<UserCreated>()
            {
                Source = "IdentityService.Create",
                Payload = new UserCreated(Id, GetUserId() ?? Guid.Empty, Name, Surname),
                Metadata = new(1, 0)
            });
        }
        
    }
}