
using System.Text.Json;
using AuditService.Entities;
using AuditService.Repositories;
using SharedBlocks.Shared.Domain;
using SharedBlocks.Shared.Domain.DTOs;
using SharedBlocks.Shared.Queue;
using SharedBlocks.Shared.Queue.MassTransit;

namespace AuditService.Worker
{
    public class WorkerService : BackgroundService
    {
        private readonly IRabbitMQClient _rabbit;
        private IServiceScopeFactory _serviceScopeFactory;
        public WorkerService(
        IRabbitMQClient rabbit,
        IServiceScopeFactory serviceScopeFactory)
        {
            _rabbit = rabbit;
            _serviceScopeFactory = serviceScopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var scope = _serviceScopeFactory.CreateScope();
            var _enterpiseServiceBus = scope.ServiceProvider.GetRequiredService<IEnterpriseServiceBus>();
            await _rabbit.MessageDeclareAsync("Message.Queue.Service", true, false, false);
            await _rabbit.ConsumeMessage<object>(async (model, ea) =>
            {
                try
                {
                    var el = JsonSerializer.Deserialize<EventEnlope<JsonElement>>(ea.Body.ToArray());
                    var type = Type.GetType(el.EventType);
                    
                    if (type == null)
                    {
                        Console.WriteLine($"[AuditWorker] ERROR: Could not resolve type: {el.EventType}");
                        return;
                    }
                    
                    using var scope = _serviceScopeFactory.CreateScope();
                    var dispatcher = scope.ServiceProvider.GetRequiredService<IEventHandlerDispatcher>();
                    await dispatcher.DispatchAsync((IDomainEvent)el.Payload.Deserialize(type));
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[AuditWorker] ERROR: {ex.Message}");
                }
            },"Message.Queue.Service");
        }
    }
    public class AuditCreateEventHandler : IDomainEventHandler<SharedBlocks.Shared.Domain.DTOs.AuditCreateEvent>
    {
        private readonly IAuditLogRepository _auditRepository;

        public AuditCreateEventHandler(IAuditLogRepository auditRepository)
        {
            _auditRepository = auditRepository;
        }

        public async Task HandleAsync(SharedBlocks.Shared.Domain.DTOs.AuditCreateEvent _event)
        {
            var audit = AuditLog.Create(_event.Action, _event.UserId, _event.EntityType, _event.EntityId);
            await _auditRepository.LogAsync(audit);
        }
    }
}