using MongoDB.Driver;
using SharedBlocks.Shared.Database;
using AuditService.Entities;

namespace AuditService.Repositories
{
    public class AuditLogRepository : ReadOnlyRepository<AuditLog>, IAuditLogRepository
    {
        private readonly IMongoDatabase _db;

        public AuditLogRepository(IMongoDatabase db) : base(db)
        {
            _db = db;
        }

        public async Task<AuditLog> LogAsync(AuditLog log)
        {
            await Collection.InsertOneAsync(log);
            return log;
        }
    }
}
