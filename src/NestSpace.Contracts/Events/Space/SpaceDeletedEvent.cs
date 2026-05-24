namespace NestSpace.Contracts.Events.Space;

public sealed class SpaceDeletedEvent
{
    public Guid SpaceId { get; set; }
    public DateTimeOffset DeletedAt { get; set; }
}
