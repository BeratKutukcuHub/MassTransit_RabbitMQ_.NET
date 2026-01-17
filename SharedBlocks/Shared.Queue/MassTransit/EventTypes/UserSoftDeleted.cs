
using SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta;

namespace SharedBlocks.Shared.Queue.MassTransit.EventTypes
{
    public record UserSoftDeleted(Guid id, bool isSentMail) : IPayload;
}