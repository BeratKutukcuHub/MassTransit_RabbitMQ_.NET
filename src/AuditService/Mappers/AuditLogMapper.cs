using AuditService.DTOs;
using AuditService.Entities;

namespace AuditService.Mappers
{
    public static class AuditLogMapper
    {
        public static AuditLog ToEntity(CreateAuditLogDto dto)
        {
            return AuditLog.Create(dto.Action, Guid.Parse(dto.UserId), dto.EntityType, Guid.Parse(dto.EntityId));
        }

        public static AuditLogResponseDto ToResponseDto(AuditLog entity)
        {
            return new AuditLogResponseDto
            {
                Id = entity.Id,
                Action = entity.Action,
                UserId = entity.UserId,
                EntityType = entity.EntityType,
                EntityId = entity.EntityId,
                Timestamp = entity.Timestamp,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        public static List<AuditLogResponseDto> ToResponseDtoList(List<AuditLog> entities)
        {
            return entities.Select(ToResponseDto).ToList();
        }
    }
}
