namespace NestSpace.Contracts.Events.Space;

public sealed class SpaceActivityLogEvent
{
    public Guid SpaceId  { get; set; }
    public Guid MemberId { get; set; }

    public string Type { get; set; } = string.Empty;

    public Dictionary<string, string> Params { get; set; } = new();

    public DateTimeOffset ActivityAt { get; set; }
}
