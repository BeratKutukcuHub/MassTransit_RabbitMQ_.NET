using MongoDB.Driver;

namespace SharedBlocks.Shared.Database.UOW
{
    public abstract class UnitofWork : IUnitofWork
    {
        private readonly IMongoClient _db;

        public UnitofWork(IMongoClient db)
        {
            _db = db;
        }

        protected async Task TransactionAsync(Func<IClientSessionHandle, Task> method, CancellationToken cancellationToken=default)
        {
            using var session = await _db.StartSessionAsync(cancellationToken: cancellationToken);
            try
            {
                session.StartTransaction();
                await method(session);
                await session.CommitTransactionAsync(cancellationToken);
            }
            catch (Exception)
            {
                await session.AbortTransactionAsync(cancellationToken);
            }
        }
    }
}