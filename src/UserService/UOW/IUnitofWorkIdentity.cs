using MongoDB.Driver;
using SharedBlocks.Shared.Cache;
using SharedBlocks.Shared.Database.UOW;
using UserService.Repositories;

namespace UserService.UOW
{
    public interface IUnitofWorkIdentity : IUnitofWork
    {
        IIdentityRepository IdentityRepository { get; }
        IRoleRepository RoleRepository { get; }
        IUserProfileRepository UserProfileRepository { get; }
        IInMemoryCache Cache { get; }
    }
    public class UnitofWorkIdentity : UnitofWork, IUnitofWorkIdentity
    {
        public IInMemoryCache Cache { get; }
        public IIdentityRepository IdentityRepository { get; }
        public IRoleRepository RoleRepository { get; }
        public IUserProfileRepository UserProfileRepository { get; }
        public UnitofWorkIdentity(IMongoClient db,
        IIdentityRepository identityRepository,
        IRoleRepository roleRepository,
        IUserProfileRepository userProfileRepository,
        IInMemoryCache cache) : base(db)
        {
            IdentityRepository = identityRepository;
            RoleRepository = roleRepository;
            UserProfileRepository = userProfileRepository;
            Cache = cache;
        }
    }
}