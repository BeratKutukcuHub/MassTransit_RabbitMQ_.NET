using SharedBlocks.Shared.Values;
using UserService.Entities;
using UserService.Repositories;

namespace UserService.Services
{
    public interface IIdentityService : IServiceManager<IIdentityRepository, Identity>
    {
        Task<Identity?> GetByIdAsync(Guid Id, bool publishEvent = true);
    }
}