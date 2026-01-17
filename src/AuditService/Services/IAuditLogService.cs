using SharedBlocks.Shared.Values;
using AuditService.Entities;
using AuditService.Repositories;

namespace AuditService.Services
{
    public interface IAuditLogService
    {
        Task<AuditLog?> GetByIdAsync(Guid id);
        Task<List<AuditLog>> GetAllAsync();
        Task<PagedResult<AuditLog>> GetPagedAsync(QueryParameters parameters);
        Task<List<AuditLog>> SearchAsync(System.Linq.Expressions.Expression<Func<AuditLog, bool>> predicate);
        Task<AuditLog> LogAsync(AuditLog log);
    }
}
