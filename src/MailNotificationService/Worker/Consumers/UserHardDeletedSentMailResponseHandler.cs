using MailNotificationService.Services;
using MassTransit;
using SharedBlocks.Shared.Queue;
using SharedBlocks.Shared.Queue.MassTransit;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta;

namespace MailNotificationService.Worker.Consumers
{
    public class UserHardDeletedSentMailResponseHandler : IConsumer<TRequest<UserHardDeletedSentMail>>
    {
        private readonly IMailNotificationService _mailNotificationService;
        
        public UserHardDeletedSentMailResponseHandler(IMailNotificationService mailNotificationService)
        {
            _mailNotificationService = mailNotificationService;
        }

        public async Task Consume(ConsumeContext<TRequest<UserHardDeletedSentMail>> context)
        {
            var message = context.Message;
            Console.WriteLine($"[MailNotificationService.UserHardDeletedSentMailResponseHandler] Processing mail deletion for user: {message.Datas.Payload.id}");
            
            var mail = await _mailNotificationService.GetByIdAsync(message.Datas.Payload.id);
            if (mail != null)
            {
                await _mailNotificationService.DeleteAsync(mail);
                await context.RespondAsync(new TRequest<UserHardDeletedSentMailResponse>
                {
                    Datas = new TEventEnvelope<UserHardDeletedSentMailResponse>
                    {
                        Metadata = new Metadata(1, 0),
                        Payload = new UserHardDeletedSentMailResponse(message.Datas.Payload.id, true),
                        Source = "MailNotificationService.Delete"
                    }
                });
                Console.WriteLine($"[MailNotificationService.UserHardDeletedSentMailResponseHandler] Mail notification deleted for user: {message.Datas.Payload.id}");
            }
            else
            {
                await context.RespondAsync(new TRequest<UserHardDeletedSentMailResponse>
                {
                    Datas = new TEventEnvelope<UserHardDeletedSentMailResponse>
                    {
                        Metadata = new Metadata(1, 0),
                        Payload = new UserHardDeletedSentMailResponse(message.Datas.Payload.id, false),
                        Source = "MailNotificationService.Delete"
                    }
                });
                Console.WriteLine($"[MailNotificationService.UserHardDeletedSentMailResponseHandler] Mail notification not found for user: {message.Datas.Payload.id}");
            }
        }
    }
}