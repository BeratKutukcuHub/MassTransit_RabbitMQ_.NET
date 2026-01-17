using MongoDB.Driver;
using SharedBlocks.Shared.Database;
using UserService.Entities;

namespace UserService.Repositories
{
    public class RoleRepository : Repository<Role>, IRoleRepository
    {
        public RoleRepository(IMongoDatabase db) : base(db)
        {
        }
    }
}