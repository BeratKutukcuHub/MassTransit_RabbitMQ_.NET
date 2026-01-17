using System.Security.Claims;
using AuditService.Entities;
using AuditService.Services;
using MassTransit;
using SharedBlocks.Shared.Queue;
using SharedBlocks.Shared.Queue.MassTransit;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes;
using SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta;

namespace AuditService.Worker.Consumers
{
    public class UserHardDeletedHandler : IConsumer<TRequest<UserHardDeleted>>
    {
        private readonly IAuditLogService _auditLog;
        
        public UserHardDeletedHandler(IAuditLogService auditLog)
        {
            _auditLog = auditLog;
        }

        public async Task Consume(ConsumeContext<TRequest<UserHardDeleted>> context)
        {
            var message = context.Message;
            Console.WriteLine($"[AuditService.UserHardDeletedHandler] Processing delete for user: {message.Datas.Payload.id}");
            
            string? userId = HttpContextAccesorStatic
            .Accesor?.HttpContext?.User.Claims.FirstOrDefault(x => x.Type == ClaimTypes.NameIdentifier)?.Value ?? null;
            
            // Audit log oluştur
            await _auditLog.LogAsync(
                AuditLog.Create(
                    "Delete",
                    string.IsNullOrWhiteSpace(userId) ? Guid.Empty : Guid.Parse(userId),
                    "IdentityUser",
                    message.Datas.Payload.id
                )
            );
            
            Console.WriteLine($"[AuditService.UserHardDeletedHandler] Audit log created: Delete user {message.Datas.Payload.id}");
            
            // Response dön
            await context.RespondAsync(new TRequest<UserHardDeletedResponse>
            {
                Datas = new TEventEnvelope<UserHardDeletedResponse>
                {
                    Metadata = new Metadata(1, 0),
                    Payload = new UserHardDeletedResponse(message.Datas.Payload.id, true, message.Datas.Payload.email),
                    Source = "AuditService.Delete"
                }
            });
        }
    }
}