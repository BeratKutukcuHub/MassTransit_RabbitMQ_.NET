namespace AuditService.DTOs
{
    public class CreateAuditLogDto
    {
        public string Action { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string EntityType { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
    }

    public class AuditLogResponseDto
    {
        public Guid Id { get; set; }
        public string Action { get; set; } = string.Empty;
        public Guid UserId { get; set; } = Guid.Empty;
        public string EntityType { get; set; } = string.Empty;
        public Guid EntityId { get; set; } = Guid.Empty;
        public DateTime Timestamp { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
