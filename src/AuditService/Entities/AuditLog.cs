using SharedBlocks.Shared.Domain;
namespace AuditService.Entities
{
    public class AuditLog : BaseEntity
    {
        public string Action { get; private set; }
        public Guid UserId { get; private set; }
        public string EntityType { get; private set; }
        public Guid EntityId { get; private set; }
        public DateTime Timestamp { get; private set; }

        private AuditLog(string action, Guid userId, string entityType, Guid entityId)
        {
            Id = Guid.NewGuid();
            Timestamp = DateTime.UtcNow;
            Action = action;
            UserId = userId;
            EntityType = entityType;
            EntityId = entityId;
        }

        public static AuditLog Create(string action, Guid userId, string entityType, Guid entityId)
        {
            return new AuditLog(action, userId, entityType, entityId)
            {
            };
        }
    }
}
