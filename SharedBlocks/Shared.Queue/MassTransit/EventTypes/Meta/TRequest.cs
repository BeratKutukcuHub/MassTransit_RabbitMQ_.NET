namespace SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta
{
    public class TRequest<Payload> where Payload : IPayload
    {
        private Guid _messageId = Guid.NewGuid();
        public Guid MessageId { get => _messageId; set=> _messageId = string
        .IsNullOrEmpty(value.ToString()) is false ? value : _messageId ; }
        public TEventEnvelope<Payload> Datas { get; set; }
    }
}