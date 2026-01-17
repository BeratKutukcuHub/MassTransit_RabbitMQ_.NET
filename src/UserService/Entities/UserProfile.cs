using SharedBlocks.Shared.Domain;
namespace UserService.Entities
{
    public class UserProfile : BaseEntity
    {
        public string Name { get; private set; }
        public string Surname { get; private set; }
        public string PhoneNumber { get; private set; }
        public Address Address { get; private set; }
        public List<SocialMedia> SocialMedia { get; private set; }

        private UserProfile()
        {
            Name = string.Empty;
            Surname = string.Empty;
            PhoneNumber = string.Empty;
            Address = new Address();
            SocialMedia = new List<SocialMedia>();
        }

        public static UserProfile Create(string name, string surname, string phoneNumber, Address address, List<SocialMedia> socialMedia)
        {
            return new UserProfile
            {
                Id = Guid.NewGuid(),
                Name = name,
                Surname = surname,
                PhoneNumber = phoneNumber,
                Address = address,
                SocialMedia = socialMedia,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }

        public void Update(string name, string surname, string phoneNumber, Address address, List<SocialMedia> socialMedia)
        {
            Name = name;
            Surname = surname;
            PhoneNumber = phoneNumber;
            Address = address;
            SocialMedia = socialMedia;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}