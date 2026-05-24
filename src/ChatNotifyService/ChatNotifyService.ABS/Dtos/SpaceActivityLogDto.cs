namespace ChatNotifyService.ABS.Dtos;

public class SpaceActivityLogDto
{
    public Guid Id { get; set; }

    public Guid SpaceId { get; set; }

    public Guid MemberId { get; set; }

    public string Type { get; set; } = string.Empty;

    public Dictionary<string, string> Params { get; set; } = new();

    public string Description { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; }
}

public class SpaceActivityLogCreateDto
{
    public Guid SpaceId { get; set; }

    public Guid MemberId { get; set; }

    public string Type { get; set; } = string.Empty;

    public Dictionary<string, string> Params { get; set; } = new();
}
