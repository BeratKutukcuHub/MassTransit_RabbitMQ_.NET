using UserService.DTOs;
using UserService.Entities;

namespace UserService.Mappers
{
    public static class UserProfileMapper
    {
        public static UserProfile ToEntity(CreateUserProfileDto dto)
        {
            var address = new Address
            {
                Street = dto.Address.Street,
                City = dto.Address.City,
                Country = dto.Address.Country
            };

            var socialMedia = dto.SocialMedia.Select(sm => new SocialMedia
            {
                SocialMediaType = sm.Type,
                Url = sm.Url
            }).ToList();

            return UserProfile.Create(dto.Name, dto.Surname, dto.PhoneNumber, address, socialMedia);
        }

        public static UserProfileResponseDto ToResponseDto(UserProfile entity)
        {
            return new UserProfileResponseDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Surname = entity.Surname,
                PhoneNumber = entity.PhoneNumber,
                Address = new AddressDto
                {
                    Street = entity.Address.Street,
                    City = entity.Address.City,
                    Country = entity.Address.Country
                },
                SocialMedia = entity.SocialMedia.Select(sm => new SocialMediaDto
                {
                    Type = sm.SocialMediaType,
                    Url = sm.Url
                }).ToList(),
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        public static List<UserProfileResponseDto> ToResponseDtoList(List<UserProfile> entities)
        {
            return entities.Select(ToResponseDto).ToList();
        }
    }
}
