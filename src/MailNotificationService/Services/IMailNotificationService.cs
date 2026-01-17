using SharedBlocks.Shared.Values;
using MailNotificationService.Entities;
using MailNotificationService.Repositories;

namespace MailNotificationService.Services
{
    public interface IMailNotificationService : IServiceManager<IMailNotificationRepository, MailNotification>
    {
    }
}
