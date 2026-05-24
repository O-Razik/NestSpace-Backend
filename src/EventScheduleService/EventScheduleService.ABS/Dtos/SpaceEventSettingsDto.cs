namespace EventScheduleService.ABS.Dtos;

public class SpaceEventSettingsDto
{
    public Guid SpaceId { get; init; }
    public DateTimeOffset NumeratorWeekStart { get; init; }
}

public class UpdateSpaceEventSettingsDto
{
    public Guid SpaceId { get; set; }
    public DateTimeOffset NumeratorWeekStart { get; set; }
}
