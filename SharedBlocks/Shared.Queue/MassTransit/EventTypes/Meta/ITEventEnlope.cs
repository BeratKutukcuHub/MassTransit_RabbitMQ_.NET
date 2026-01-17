namespace SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta
{
    public class TEventEnvelope<TPayload>
    where TPayload : IPayload
    {
        public string EventId { get; init; } = Guid.NewGuid().ToString();
        public string EventType { get; init; } = typeof(TPayload).Name;
        public string Source { get; set; }
        public TPayload Payload { get; set; }
        public Metadata Metadata { get; set; }
        public DateTime OccurredAt { get; init; } = DateTime.UtcNow;
    }
}