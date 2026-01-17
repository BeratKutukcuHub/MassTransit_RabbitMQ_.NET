using SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta;

namespace SharedBlocks.Shared.Queue.MassTransit.EventTypes
{
    public record UserViewed(Guid Id, Guid viewedBy, string Name, string Email) : IPayload;
}
