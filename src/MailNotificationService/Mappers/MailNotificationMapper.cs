using MailNotificationService.DTOs;
using MailNotificationService.Entities;

namespace MailNotificationService.Mappers
{
    public static class MailNotificationMapper
    {
        public static MailNotification ToEntity(CreateMailNotificationDto dto)
        {
            return MailNotification.Create(dto.To, dto.Subject, dto.Body);
        }

        public static MailNotificationResponseDto ToResponseDto(MailNotification entity)
        {
            return new MailNotificationResponseDto
            {
                Id = entity.Id,
                To = entity.To,
                Subject = entity.Subject,
                Body = entity.Body,
                IsSent = entity.IsSent,
                SentAt = entity.SentAt,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        public static List<MailNotificationResponseDto> ToResponseDtoList(List<MailNotification> entities)
        {
            return entities.Select(ToResponseDto).ToList();
        }
    }
}
