using MailNotificationService.Services;
using MassTransit;
using SharedBlocks.Shared.Queue;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta;

namespace MailNotificationService.Worker.Consumers
{
    public class UserHardDeletedHandler : IConsumer<TRequest<UserHardDeleted>>
    {
        private readonly IMailNotificationService _mailNotificationService;
        
        public UserHardDeletedHandler(IMailNotificationService mailNotificationService)
        {
            _mailNotificationService = mailNotificationService;
        }

        public async Task Consume(ConsumeContext<TRequest<UserHardDeleted>> context)
        {
            var message = context.Message;
            Console.WriteLine($"[MailNotificationService.UserHardDeletedHandler] Processing mail deletion for user: {message.Datas.Payload.id}");
            
            var mails = await _mailNotificationService.FindAsync(m => m.To == message.Datas.Payload.email);
            
            if (mails != null)
            {
                    await _mailNotificationService.DeleteAsync(mails);
                Console.WriteLine($"[MailNotificationService.UserHardDeletedHandler] {message.Datas.Payload.email} mail notification(s) deleted for user: {message.Datas.Payload.email}");
            }
            else
            {
                Console.WriteLine($"[MailNotificationService.UserHardDeletedHandler] No mail notification found for user: {message.Datas.Payload.email}");
            }
            
            // Response dön
            await context.RespondAsync(new TRequest<UserHardDeletedSentMailResponse>
            {
                Datas = new TEventEnvelope<UserHardDeletedSentMailResponse>
                {
                    Metadata = new Metadata(1, 0),
                    Payload = new UserHardDeletedSentMailResponse(message.Datas.Payload.id, true),
                    Source = "MailNotificationService.Delete"
                }
            });
        }
    }
}
