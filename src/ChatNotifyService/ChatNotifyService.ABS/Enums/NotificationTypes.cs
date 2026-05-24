namespace ChatNotifyService.ABS.Enums;

public static class NotificationTypes
{
    public static readonly string TaskDeadline        = "task_deadline";
    public static readonly string ScheduleEventSoon   = "schedule_event_soon";
    public static readonly string SoloEventCreated    = "solo_event_created";
    public static readonly string SoloEventUpdated    = "solo_event_updated";
    public static readonly string SoloEventDeleted    = "solo_event_deleted";
    public static readonly string RegularEventCreated = "regular_event_created";
    public static readonly string RegularEventUpdated = "regular_event_updated";
    public static readonly string RegularEventDeleted = "regular_event_deleted";
}
