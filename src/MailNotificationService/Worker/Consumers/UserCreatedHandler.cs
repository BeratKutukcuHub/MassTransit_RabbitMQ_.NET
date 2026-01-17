using MailNotificationService.Entities;
using MailNotificationService.Services;
using MassTransit;
using SharedBlocks.Shared.Queue.MassTransit;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta;

namespace MailNotificationService.Worker.Consumers
{
    public class UserCreatedHandler : IConsumer<TEventEnvelope<UserCreated>>
    {
        private readonly IMailNotificationService _service;
        public UserCreatedHandler(IMailNotificationService service)
        {
            _service = service;
        }

        public async Task Consume(ConsumeContext<TEventEnvelope<UserCreated>> context)
        {
            Console.WriteLine("[MailNotificationService.UserCreatedHandler] Message consumed!");
            var envelope = context.Message;
            var userCreated = envelope.Payload;
            
            // Mail notification oluştur
            await _service.AddAsync(MailNotification.Create(
                userCreated.Surname,
                "Welcome to our platform!",
                $"Hello {userCreated.Name}, your account has been created successfully."
            ));
            
            Console.WriteLine($"[MailNotificationService.UserCreatedHandler] Mail notification created for: {userCreated.Name} ({userCreated.Surname})");
        }
    }
}