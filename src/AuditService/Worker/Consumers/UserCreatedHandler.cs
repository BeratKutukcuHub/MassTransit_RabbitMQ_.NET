using AuditService.Entities;
using AuditService.Services;
using MassTransit;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta;

namespace AuditService.Worker.Consumers
{
    public class UserCreatedHandler : IConsumer<TEventEnvelope<UserCreated>>
    {
        private readonly IAuditLogService _auditLog;

        public UserCreatedHandler(IAuditLogService auditLog)
        {
            _auditLog = auditLog;
        }

        public async Task Consume(ConsumeContext<TEventEnvelope<UserCreated>> context)
        {
            var instanceId = Environment.MachineName + "_" + Environment.ProcessId;
            Console.WriteLine($"[AuditService.UserCreatedHandler-{instanceId}] Message consumed!");
            
            var envelope = context.Message;
            var userCreated = envelope.Payload;
            
            // Audit log oluştur
            await _auditLog.LogAsync(AuditLog.Create(
                "Create",
                userCreated.createdBy,
                "IdentityUser",
                userCreated.Id
            ));
            
            Console.WriteLine($"[AuditService.UserCreatedHandler-{instanceId}] Audit log created: User {userCreated.Name} (ID: {userCreated.Id})");
        }
    }
}