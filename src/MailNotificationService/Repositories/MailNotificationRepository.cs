using MongoDB.Driver;
using SharedBlocks.Shared.Database;
using MailNotificationService.Entities;

namespace MailNotificationService.Repositories
{
    public class MailNotificationRepository : Repository<MailNotification>, IMailNotificationRepository
    {
        public MailNotificationRepository(IMongoDatabase db) : base(db)
        {
        }
    }
}
