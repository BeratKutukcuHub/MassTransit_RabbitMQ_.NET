using UserService.DTOs;
using UserService.Entities;

namespace UserService.Mappers
{
    public static class IdentityMapper
    {
        public static Identity ToEntity(CreateIdentityDto dto)
        {
            var passwordHash = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(dto.Password));
            var passwordSalt = Guid.NewGuid().ToString();

            return Identity.Create(dto.Name, dto.Email, passwordHash, passwordSalt, dto.RoleIds);
        }

        public static IdentityResponseDto ToResponseDto(Identity entity)
        {
            return new IdentityResponseDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Email = entity.Email,
                RoleIds = entity.RoleIds,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        public static List<IdentityResponseDto> ToResponseDtoList(List<Identity> entities)
        {
            return entities.Select(ToResponseDto).ToList();
        }
    }
}
