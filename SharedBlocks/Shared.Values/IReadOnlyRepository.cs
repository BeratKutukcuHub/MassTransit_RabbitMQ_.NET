using System.Linq.Expressions;

namespace SharedBlocks.Shared.Values
{
    public interface IReadOnlyRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(Guid Id);
        Task<T?> FindAsync(Expression<Func<T, bool>> expression);
        Task<List<T>> GetAllAsync();
        Task<PagedResult<T>> GetPagedAsync(QueryParameters parameters);
        Task<List<T>> SearchAsync(Expression<Func<T, bool>> predicate);
    }
    
}