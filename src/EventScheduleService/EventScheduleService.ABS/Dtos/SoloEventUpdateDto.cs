namespace EventScheduleService.ABS.Dtos;

public class SoloEventUpdateDto
{
    public Guid Id { get; set; }

    public Guid? SubgroupId { get; set; }

    public string Title { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public DateTimeOffset StartDate { get; set; }
    
    public DateTimeOffset EndDate { get; set; }
    
    public bool IsYearly { get; set; }
    
    public IList<Guid> TagIds { get; set; } = [];
}
