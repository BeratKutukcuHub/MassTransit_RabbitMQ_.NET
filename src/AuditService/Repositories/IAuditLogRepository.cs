using SharedBlocks.Shared.Values;
using AuditService.Entities;

namespace AuditService.Repositories
{
    public interface IAuditLogRepository : IReadOnlyRepository<AuditLog>
    {
        Task<AuditLog> LogAsync(AuditLog log);
    }
}
