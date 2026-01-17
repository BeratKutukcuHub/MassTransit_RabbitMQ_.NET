using MongoDB.Driver;
using SharedBlocks.Shared.Cache;
using SharedBlocks.Shared.Database.UOW;
using MailNotificationService.Repositories;

namespace MailNotificationService.UOW
{
    public interface IUnitofWorkMailNotification : IUnitofWork
    {
        IMailNotificationRepository MailNotificationRepository { get; }
        IInMemoryCache Cache { get; }
    }
    public class UnitofWorkMailNotification : UnitofWork, IUnitofWorkMailNotification
    {
        public IInMemoryCache Cache { get; }
        public IMailNotificationRepository MailNotificationRepository { get; }
        public UnitofWorkMailNotification(IMongoClient db,
        IMailNotificationRepository mailNotificationRepository,
        IInMemoryCache cache) : base(db)
        {
            MailNotificationRepository = mailNotificationRepository;
            Cache = cache;
        }
    }
}
