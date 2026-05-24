namespace NestSpace.Contracts.Events.Space;

public sealed class SpaceMemberRoleChangedEvent
{
    public Guid SpaceId { get; set; }
    public Guid UserId  { get; set; }

    public long NewPermissions      { get; set; }
    public long PreviousPermissions { get; set; }

    public DateTimeOffset ChangedAt { get; set; }
}
