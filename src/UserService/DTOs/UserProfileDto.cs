using UserService.Entities;

namespace UserService.DTOs
{
    public class CreateUserProfileDto
    {
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public AddressDto Address { get; set; } = new();
        public List<SocialMediaDto> SocialMedia { get; set; } = new();
    }

    public class UpdateUserProfileDto
    {
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public AddressDto Address { get; set; } = new();
        public List<SocialMediaDto> SocialMedia { get; set; } = new();
    }

    public class UserProfileResponseDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public AddressDto Address { get; set; } = new();
        public List<SocialMediaDto> SocialMedia { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class AddressDto
    {
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }

    public class SocialMediaDto
    {
        public SocialMediaType Type { get; set; }
        public string Url { get; set; } = string.Empty;
    }
}
