namespace NestSpace.Contracts.Events.Space;

public sealed class SpaceMemberAddedEvent
{
    public Guid SpaceId { get; set; }
    public Guid UserId  { get; set; }
    public Guid RoleId  { get; set; }
    public DateTimeOffset AddedAt { get; set; }
}
