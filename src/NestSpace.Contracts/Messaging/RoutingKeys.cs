namespace NestSpace.Contracts.Messaging;

public static class RoutingKeys
{
    public const string SpaceCreate             = "space.create";
    public const string SpaceDeleted           = "space.deleted";
    public const string SpaceMemberAdded       = "space.member.added";
    public const string SpaceMemberRemoved     = "space.member.removed";
    public const string SpaceMemberRoleChanged = "space.member.role.changed";

    public const string SpaceActivityLog       = "space.activity.log";

    public const string SoloEventCreated       = "schedule.solo.created";
    public const string SoloEventUpdated       = "schedule.solo.updated";
    public const string SoloEventDeleted       = "schedule.solo.deleted";
    public const string RegularEventCreated    = "schedule.regular.created";
    public const string RegularEventUpdated    = "schedule.regular.updated";
    public const string RegularEventDeleted    = "schedule.regular.deleted";
    public const string ScheduleEventReminder  = "schedule.event.reminder";
}
