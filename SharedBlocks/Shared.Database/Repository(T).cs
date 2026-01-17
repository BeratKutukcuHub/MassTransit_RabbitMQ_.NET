using System.Linq.Expressions;
using System.Reflection;
using MongoDB.Driver;
using SharedBlocks.Shared.Domain;
using SharedBlocks.Shared.Values;

namespace SharedBlocks.Shared.Database
{
    public abstract class Repository<T> : IRepository<T>
    where T : BaseEntity
    {
        private readonly IMongoDatabase _db;
        protected Repository(IMongoDatabase db)
        {
            _db = db;
        }

        protected IMongoCollection<T> Collection => _db.GetCollection<T>(typeof(T).Name);

        public async Task<T?> GetByIdAsync(Guid Id)
        {
            return await Collection.Find(x => x.Id == Id).FirstOrDefaultAsync();
        }

        public async Task<T?> FindAsync(Expression<Func<T, bool>> expression)
        {
            return await Collection.Find(expression).FirstOrDefaultAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await Collection.Find(_ => true).ToListAsync();
        }

        public async Task<PagedResult<T>> GetPagedAsync(QueryParameters parameters)
        {
            var filter = Builders<T>.Filter.Empty;
            
            var totalCount = await Collection.CountDocumentsAsync(filter);
            
            var findFluent = Collection.Find(filter);

            // Sorting
            if (!string.IsNullOrEmpty(parameters.SortBy))
            {
                var sortDefinition = parameters.SortDescending
                    ? Builders<T>.Sort.Descending(parameters.SortBy)
                    : Builders<T>.Sort.Ascending(parameters.SortBy);
                findFluent = findFluent.Sort(sortDefinition);
            }

            // Pagination
            var items = await findFluent
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Limit(parameters.PageSize)
                .ToListAsync();

            return new PagedResult<T>
            {
                Items = items,
                TotalCount = (int)totalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        public async Task<List<T>> SearchAsync(Expression<Func<T, bool>> predicate)
        {
            return await Collection.Find(predicate).ToListAsync();
        }

        public async Task<T> AddAsync(T entity)
        {
            await Collection.InsertOneAsync(entity);
            return entity;
        }

        public async Task<T> UpdateAsync(T entity)
        {
            var result = await Collection.ReplaceOneAsync(x => x.Id == entity.Id, entity);
            if (result.ModifiedCount > 0)
            {
                return entity;
            }
            throw new Exception("Failed to update entity");
        }

        public async Task<bool> DeleteAsync(T entity)
        {
            var result = await Collection.DeleteOneAsync(x => x.Id == entity.Id);
            return result.DeletedCount > 0;
        }
    }

    public abstract class ReadOnlyRepository<T> : IReadOnlyRepository<T>
    where T : BaseEntity
    {
        private readonly IMongoDatabase _db;
        protected ReadOnlyRepository(IMongoDatabase db)
        {
            _db = db;
        }

        protected IMongoCollection<T> Collection => _db.GetCollection<T>(typeof(T).Name);

        public async Task<T?> GetByIdAsync(Guid Id)
        {
            return await Collection.Find(x => x.Id == Id).FirstOrDefaultAsync();
        }

        public async Task<T?> FindAsync(Expression<Func<T, bool>> expression)
        {
            return await Collection.Find(expression).FirstOrDefaultAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await Collection.Find(_ => true).ToListAsync();
        }

        public async Task<PagedResult<T>> GetPagedAsync(QueryParameters parameters)
        {
            var filter = Builders<T>.Filter.Empty;
            
            var totalCount = await Collection.CountDocumentsAsync(filter);
            
            var findFluent = Collection.Find(filter);

            // Sorting
            if (!string.IsNullOrEmpty(parameters.SortBy))
            {
                var sortDefinition = parameters.SortDescending
                    ? Builders<T>.Sort.Descending(parameters.SortBy)
                    : Builders<T>.Sort.Ascending(parameters.SortBy);
                findFluent = findFluent.Sort(sortDefinition);
            }

            // Pagination
            var items = await findFluent
                .Skip((parameters.PageNumber - 1) * parameters.PageSize)
                .Limit(parameters.PageSize)
                .ToListAsync();

            return new PagedResult<T>
            {
                Items = items,
                TotalCount = (int)totalCount,
                PageNumber = parameters.PageNumber,
                PageSize = parameters.PageSize
            };
        }

        public async Task<List<T>> SearchAsync(Expression<Func<T, bool>> predicate)
        {
            return await Collection.Find(predicate).ToListAsync();
        }
    }
}