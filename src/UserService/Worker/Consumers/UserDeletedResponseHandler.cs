using MassTransit;
using SharedBlocks.Shared.Queue;
using SharedBlocks.Shared.Queue.MassTransit;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta;

namespace UserService.Worker.Consumers
{
    public class UserDeletedResponseHandler : IConsumer<TRequest<UserHardDeletedResponse>>
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public UserDeletedResponseHandler(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        public async Task Consume(ConsumeContext<TRequest<UserHardDeletedResponse>> context)
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var _serviceBus = scope.ServiceProvider.GetRequiredService<IEnterpriseServiceBus>();
            var message = context.Message;
            Console.WriteLine($"[IdentityService.Consumers] {message.Datas.Payload.id} is deleting mail...");
            
            if (message.Datas.Payload.isSuccess)
            {
                await _serviceBus.RequestResponsePublish<UserHardDeletedSentMail>(x =>
                {
                    x.Datas.Metadata = new Metadata(1, 0);
                    x.Datas.Payload = new UserHardDeletedSentMail(message.Datas.Payload.id, message.Datas.Payload.email ?? "");
                    x.Datas.Source = "IdentityService.Delete";
                });   
            }
        }
    }
}