using SharedBlocks.Shared.Domain;
namespace UserService.Entities
{
    public class Identity : BaseEntity
    {
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public string PasswordSalt { get; private set; }
        public List<Guid> RoleIds { get; private set; }

        private Identity()
        {
            Name = string.Empty;
            Email = string.Empty;
            PasswordHash = string.Empty;
            PasswordSalt = string.Empty;
            RoleIds = new List<Guid>();
        }

        public static Identity Create(string name, string email, string passwordHash, string passwordSalt, List<Guid> roleIds)
        {
            return new Identity
            {
                Id = Guid.NewGuid(),
                Name = name,
                Email = email,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt,
                RoleIds = roleIds,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public void Update(string name, string email, List<Guid> roleIds)
        {
            Name = name;
            Email = email;
            RoleIds = roleIds;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdatePassword(string passwordHash, string passwordSalt)
        {
            PasswordHash = passwordHash;
            PasswordSalt = passwordSalt;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}