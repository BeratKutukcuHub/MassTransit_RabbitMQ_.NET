using SharedBlocks.Shared.Database;
using UserService.Entities;
using UserService.Repositories;

namespace UserService.Services
{
    public class UserProfileService : ServiceManager<IUserProfileRepository, UserProfile>, IUserProfileService
    {
        public UserProfileService(IUserProfileRepository repository) : base(repository)
        {
        }
    }
}