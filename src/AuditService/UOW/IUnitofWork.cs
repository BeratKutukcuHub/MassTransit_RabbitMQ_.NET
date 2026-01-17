using MongoDB.Driver;
using SharedBlocks.Shared.Cache;
using SharedBlocks.Shared.Database.UOW;
using AuditService.Repositories;

namespace AuditService.UOW
{
    public interface IUnitofWorkAudit : IUnitofWork
    {
        IAuditLogRepository AuditLogRepository { get; }
        IInMemoryCache Cache { get; }
    }
    public class UnitofWorkAudit : UnitofWork, IUnitofWorkAudit
    {
        public IInMemoryCache Cache { get; }
        public IAuditLogRepository AuditLogRepository { get; }
        public UnitofWorkAudit(IMongoClient db,
        IAuditLogRepository auditLogRepository,
        IInMemoryCache cache) : base(db)
        {
            AuditLogRepository = auditLogRepository;
            Cache = cache;
        }
    }
}
