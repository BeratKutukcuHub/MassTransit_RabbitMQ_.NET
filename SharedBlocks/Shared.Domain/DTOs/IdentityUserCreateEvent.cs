namespace SharedBlocks.Shared.Domain.DTOs
{
    public class IdentityUserCreateEvent : IDomainEvent
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
    }
    public class AuditCreateEvent : IDomainEvent
    {
        public string Action { get; set; }
        public Guid UserId { get; set; }
        public string EntityType { get; set; }
        public Guid EntityId { get; set; }
    }
}