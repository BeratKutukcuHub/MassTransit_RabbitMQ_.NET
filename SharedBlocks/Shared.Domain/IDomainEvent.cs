using Microsoft.Extensions.DependencyInjection;
using SharedBlocks.Shared.Domain.DTOs;

namespace SharedBlocks.Shared.Domain
{
    public interface IDomainEvent{}
    public interface IDomainEventHandler<TEvent> where TEvent : IDomainEvent
    {
        Task HandleAsync(TEvent _event);
    }
    public interface IEventHandlerDispatcher
    {
        Task DispatchAsync(IDomainEvent _event);
    }
    public class EventHandlerDispatcher : IEventHandlerDispatcher
    {
        private readonly IServiceProvider _serviceProvider;

        public EventHandlerDispatcher(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task DispatchAsync(IDomainEvent _event)
        {
            var type = typeof(IDomainEventHandler<>).MakeGenericType(_event.GetType());
            dynamic handler = _serviceProvider.GetRequiredService(type);
            await handler.HandleAsync((dynamic)_event);
        }
    }
}