
using SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta;

namespace SharedBlocks.Shared.Queue.MassTransit.EventTypes
{
    public record UserCreated(Guid Id, Guid createdBy, string Name, string Surname) : IPayload;
}