namespace NestSpace.Contracts.Events.Space;

public sealed class SpaceCreateEvent
{
    public Guid SpaceId   { get; set; }
    public Guid CreatorId { get; set; }
    public IReadOnlyList<Guid> MemberIds { get; set; } = [];
    public DateTimeOffset CreatedAt { get; set; }

    public string? Language { get; set; }
}