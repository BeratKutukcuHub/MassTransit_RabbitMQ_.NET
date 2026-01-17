using System.Collections;
using System.Text.Json.Serialization;
using MassTransit;
using MassTransit.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace SharedBlocks.Shared.Queue
{
    public class EventEnlope<TEvent>
    {
        public string EventId { get; set; } = Guid.NewGuid().ToString();
        public string EventType { get; set; } = typeof(TEvent).AssemblyQualifiedName ?? typeof(TEvent).FullName ?? typeof(TEvent).Name;
        public DateTime OccurredAt { get; set; } = DateTime.UtcNow;
        public string? CorrelationId { get; set; }
        public string Source { get; set; } = string.Empty;
        public TEvent Payload { get; set; } = default!;
        public Metadata Metadata { get; set; } = new Metadata(1, 0);

        public EventEnlope()
        {
        }

        [JsonConstructor]
        public EventEnlope(string source, TEvent payload, Metadata metadata)
        {
            Source = source;
            Payload = payload;
            Metadata = metadata;
            CorrelationId = HttpContextAccesorStatic.Accesor?.HttpContext?.Request?.Headers["CorrelationId"];
        }
        public static EventEnlope<TEvent> Create(string source, TEvent payload, Metadata metadata)
            => new(source, payload, metadata);
    }
}