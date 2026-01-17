using System.Linq.Expressions;

namespace SharedBlocks.Shared.Values
{
    public interface IServiceManager<IRepository, T> 
    where IRepository : IRepository<T>
    where T : class
    {
        Task<T?> GetByIdAsync(Guid Id);
        Task<T?> FindAsync(Expression<Func<T, bool>> expression);
        Task<List<T>> GetAllAsync();
        Task<PagedResult<T>> GetPagedAsync(QueryParameters parameters);
        Task<List<T>> SearchAsync(Expression<Func<T, bool>> predicate);
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<bool> DeleteAsync(T entity);
    }
}