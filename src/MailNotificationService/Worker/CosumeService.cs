
using System.Text.Json;
using MailNotificationService.Entities;
using MailNotificationService.Services;
using SharedBlocks.Shared.Domain;
using SharedBlocks.Shared.Domain.DTOs;
using SharedBlocks.Shared.Queue;
using SharedBlocks.Shared.Values;

namespace MailNotificationService.Worker
{
    public class IdentityUserCreateEventHandler : IDomainEventHandler<IdentityUserCreateEvent>
    {
        private readonly IMailNotificationService _mailNotificationService;

        public IdentityUserCreateEventHandler(IMailNotificationService mailNotificationService)
        {
            _mailNotificationService = mailNotificationService;
        }

        public async Task HandleAsync(IdentityUserCreateEvent _event)
        {
            await _mailNotificationService.AddAsync(
                MailNotification.Create(
                    _event.Email,
                    "Identity user created successfully",
                    "Identity user created successfully"
                )
            );
        }
    }

    public class CosumeService : BackgroundService
    {
        private readonly IRabbitMQClient _rabbit;
        private readonly IServiceScopeFactory _serviceScopeFactory;

        public CosumeService(IRabbitMQClient rabbit, IServiceScopeFactory serviceScopeFactory)
        {
            _rabbit = rabbit;
            _serviceScopeFactory = serviceScopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await _rabbit.MessageDeclareAsync("Message.Queue.Service", true, false, false);
            
            await _rabbit.ConsumeMessage<IDomainEvent>(async (model, ea) =>
            {
                try
                {
                    using var scope = _serviceScopeFactory.CreateScope();
                    var eventHandlerDispatcher = scope.ServiceProvider.GetRequiredService<IEventHandlerDispatcher>();
                    
                    var seri = JsonSerializer.Deserialize<EventEnlope<JsonElement>>(ea.Body.ToArray());
                    var type = Type.GetType(seri.EventType);
                    
                    if (type == null)
                    {
                        Console.WriteLine($"[Worker] ERROR: Could not resolve type: {seri.EventType}");
                        return;
                    }
                    
                    var domainEvent = (IDomainEvent)seri.Payload.Deserialize(type);
                    await eventHandlerDispatcher.DispatchAsync(domainEvent);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[Worker] ERROR: {ex.Message}");
                }
            }, "Message.Queue.Service");
        }
    }
}