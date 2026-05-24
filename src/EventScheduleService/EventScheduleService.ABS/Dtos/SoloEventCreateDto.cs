namespace EventScheduleService.ABS.Dtos;

public class SoloEventCreateDto
{
    public Guid SpaceId { get; set; } = Guid.Empty;

    public Guid CategoryId { get; set; } = Guid.Empty;

    public Guid? SubgroupId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTimeOffset StartDate { get; set; } = DateTimeOffset.UtcNow;

    public DateTimeOffset EndDate { get; set; } = DateTimeOffset.UtcNow;

    public bool IsYearly { get; set; }

    public IList<TagDto> Tags { get; set; } = [];
}
