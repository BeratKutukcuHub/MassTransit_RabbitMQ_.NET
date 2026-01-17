using SharedBlocks.Shared.Queue.MassTransit.EventTypes.Meta;

namespace SharedBlocks.Shared.Queue.MassTransit.EventTypes
{
    public record UserHardDeleted(Guid id, string email) : IPayload;
    public record UserHardDeletedResponse(Guid id, bool isSuccess, string? email) : IPayload;
    public record UserHardDeletedSentMail(Guid id, string email) : IPayload;
    public record UserHardDeletedSentMailResponse(Guid id, bool isSuccess) : IPayload;
}