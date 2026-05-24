namespace NestSpace.Contracts.Events.Schedule;

public sealed class ScheduleEventReminderEvent
{
    public Guid EventId { get; set; }
    public Guid SpaceId { get; set; }
    public string EventTitle { get; set; } = string.Empty;
    public DateTimeOffset EventStartTime { get; set; }
    public IList<Guid> AttendeeIds { get; set; } = [];
}
