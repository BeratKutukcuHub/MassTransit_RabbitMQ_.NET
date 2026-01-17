using MassTransit;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta;
using UserService.Services;

namespace UserService.Worker.Consumers
{
    public class UserHardDeletedFinishedHandler : IConsumer<TRequest<UserHardDeletedSentMailResponse>>
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public UserHardDeletedFinishedHandler(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }

        public async Task Consume(ConsumeContext<TRequest<UserHardDeletedSentMailResponse>> context)
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var _identityService = scope.ServiceProvider.GetRequiredService<IIdentityService>();
            var message = context.Message;
            if (message.Datas.Payload.isSuccess)
            {
                var result = await _identityService.FindAsync(x => x.Id == message.Datas.Payload.id);
                if (result is null)
                {
                    Console.WriteLine($"{message.MessageId} " +
                    $"|| The {message.Datas.Payload.id} is deleted successfully");
                }
            }
            else Console.WriteLine($"{message.MessageId} " +
                $"|| The {message.Datas.Payload.id} is not deleted successfully");
        }
    }
}