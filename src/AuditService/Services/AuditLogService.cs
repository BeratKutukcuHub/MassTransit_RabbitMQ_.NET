using SharedBlocks.Shared.Values;
using AuditService.Entities;
using AuditService.Repositories;

namespace AuditService.Services
{
    public class AuditLogService : IAuditLogService
    {
        private readonly IAuditLogRepository _repository;

        public AuditLogService(IAuditLogRepository repository)
        {
            _repository = repository;
        }

        public async Task<AuditLog?> GetByIdAsync(Guid id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<List<AuditLog>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<PagedResult<AuditLog>> GetPagedAsync(QueryParameters parameters)
        {
            return await _repository.GetPagedAsync(parameters);
        }

        public async Task<List<AuditLog>> SearchAsync(System.Linq.Expressions.Expression<Func<AuditLog, bool>> predicate)
        {
            return await _repository.SearchAsync(predicate);
        }

        public async Task<AuditLog> LogAsync(AuditLog log)
        {
            return await _repository.LogAsync(log);
        }
    }
}
