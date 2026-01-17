using SharedBlocks.Shared.Database;
using MailNotificationService.Entities;
using MailNotificationService.Repositories;

namespace MailNotificationService.Services
{
    public class MailNotificationService : ServiceManager<IMailNotificationRepository, MailNotification>, IMailNotificationService
    {
        public MailNotificationService(IMailNotificationRepository repository) : base(repository)
        {
        }
    }
}
