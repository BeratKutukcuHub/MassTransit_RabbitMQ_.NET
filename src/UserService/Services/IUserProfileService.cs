using SharedBlocks.Shared.Values;
using UserService.Entities;
using UserService.Repositories;

namespace UserService.Services
{
    public interface IUserProfileService : IServiceManager<IUserProfileRepository, UserProfile> { }
}