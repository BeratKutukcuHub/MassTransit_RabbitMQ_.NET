using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;
using SharedBlocks.Shared.Database;
using UserService.Entities;

namespace UserService.Repositories
{
    public class IdentityRepository : Repository<Identity>, IIdentityRepository
    {
        public IdentityRepository(IMongoDatabase db) : base(db)
        {
        }
    }
}