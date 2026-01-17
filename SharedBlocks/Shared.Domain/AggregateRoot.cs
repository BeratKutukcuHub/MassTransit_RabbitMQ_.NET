namespace SharedBlocks.Shared.Domain
{
    public abstract class AggregateRoot
    {
        protected readonly List<IDomainEvent> _events = new List<IDomainEvent>();
        public IReadOnlyList<IDomainEvent> Events => _events;
        public void AddEvent(IDomainEvent @event)
        {
            _events.Add(@event);
        }
    }
}