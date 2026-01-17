using MongoDB.Driver;
using SharedBlocks.Shared.Database;
using UserService.Entities;

namespace UserService.Repositories
{
    public class UserProfileRepository : Repository<UserProfile>, IUserProfileRepository
    {
        public UserProfileRepository(IMongoDatabase db) : base(db)
        {
        }
    }
}