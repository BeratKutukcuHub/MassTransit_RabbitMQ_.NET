using SharedBlocks.Shared.Database;
using UserService.Entities;
using UserService.Repositories;

namespace UserService.Services
{
    public class RoleService : ServiceManager<IRoleRepository, Role>, IRoleService
    {
        public RoleService(IRoleRepository repository) : base(repository)
        {
        }
    }
}