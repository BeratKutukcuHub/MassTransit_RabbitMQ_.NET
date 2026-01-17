using SharedBlocks.Shared.Domain;
namespace UserService.Entities
{
    public class Role : BaseEntity
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public List<string> Permissions { get; private set; }

        private Role() 
        {
            Name = string.Empty;
            Description = string.Empty;
            Permissions = new List<string>();
        }

        public static Role Create(string name, string description, List<string> permissions)
        {
            return new Role
            {
                Id = Guid.NewGuid(),
                Name = name,
                Description = description,
                Permissions = permissions,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public void Update(string name, string description, List<string> permissions)
        {
            Name = name;
            Description = description;
            Permissions = permissions;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}