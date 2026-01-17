using UserService.DTOs;
using UserService.Entities;

namespace UserService.Mappers
{
    public static class RoleMapper
    {
        public static Role ToEntity(CreateRoleDto dto)
        {
            return Role.Create(dto.Name, dto.Description, dto.Permissions);
        }

        public static RoleResponseDto ToResponseDto(Role entity)
        {
            return new RoleResponseDto
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Permissions = entity.Permissions,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        public static List<RoleResponseDto> ToResponseDtoList(List<Role> entities)
        {
            return entities.Select(ToResponseDto).ToList();
        }
    }
}
