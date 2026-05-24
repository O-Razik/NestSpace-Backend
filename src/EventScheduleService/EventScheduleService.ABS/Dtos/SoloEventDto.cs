namespace EventScheduleService.ABS.Dtos;

public class SoloEventDto
{
    public Guid Id { get; init; }
    public Guid SpaceId { get; init; }
    public Guid CategoryId { get; init; }
    public Guid? SubgroupId { get; set; }
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public DateTimeOffset StartDate { get; init; }
    public DateTimeOffset EndDate { get; init; }
    public bool IsYearly { get; init; }
    public IList<TagDto> Tags { get; init; } = [];
    
}
