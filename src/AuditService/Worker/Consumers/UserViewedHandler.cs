using AuditService.Entities;
using AuditService.Services;
using MassTransit;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta;

namespace AuditService.Worker.Consumers
{
    public class UserViewedHandler : IConsumer<TEventEnvelope<UserViewed>>
    {
        private readonly IAuditLogService _auditLog;

        public UserViewedHandler(IAuditLogService auditLog)
        {
            _auditLog = auditLog;
        }

        public async Task Consume(ConsumeContext<TEventEnvelope<UserViewed>> context)
        {
            var instanceId = Environment.MachineName + "_" + Environment.ProcessId;
            Console.WriteLine($"[AuditService.UserViewedHandler-{instanceId}] Message consumed!");
            
            var envelope = context.Message;
            var userViewed = envelope.Payload;
            
            // Audit log oluştur - sadece görüntüleme kaydı
            await _auditLog.LogAsync(AuditLog.Create(
                "View",
                userViewed.viewedBy,
                "IdentityUser",
                userViewed.Id
            ));
            
            Console.WriteLine($"[AuditService.UserViewedHandler-{instanceId}] Audit log created: User {userViewed.Name} viewed (ID: {userViewed.Id})");
        }
    }
}
