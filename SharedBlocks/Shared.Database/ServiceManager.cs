using System.Linq.Expressions;
using SharedBlocks.Shared.Domain;
using SharedBlocks.Shared.Values;

namespace SharedBlocks.Shared.Database
{
    public class ServiceManager<IRepository, T> : IServiceManager<IRepository, T> where
    IRepository : IRepository<T>
    where T : BaseEntity 
    {
        protected readonly IRepository _repository;
        public ServiceManager(IRepository repository)
        {
            _repository = repository;
        }

        public virtual async Task<T?> GetByIdAsync(Guid Id)
        {
            return await _repository.GetByIdAsync(Id);
        }

        public virtual async Task<T?> FindAsync(Expression<Func<T, bool>> expression)
        {
            return await _repository.FindAsync(expression);
        }

        public virtual async Task<List<T>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public virtual async Task<PagedResult<T>> GetPagedAsync(QueryParameters parameters)
        {
            return await _repository.GetPagedAsync(parameters);
        }

        public virtual async Task<List<T>> SearchAsync(Expression<Func<T, bool>> predicate)
        {
            return await _repository.SearchAsync(predicate);
        }

        public virtual async Task<T> AddAsync(T entity)
        {
            return await _repository.AddAsync(entity);
        }

        public virtual async Task<T> UpdateAsync(T entity)
        {
            return await _repository.UpdateAsync(entity);
        }

        public virtual async Task<bool> DeleteAsync(T entity)
        {
            return await _repository.DeleteAsync(entity);
        }
    }
}