namespace NestSpace.Contracts.Messaging;

public static class QueueNames
{
    public static class Chat
    {
        public const string SpaceCreate           = "chat.space.create";
        public const string SpaceDeleted          = "chat.space.deleted";
        public const string SpaceActivityLog      = "chat.space.activity.log";
        public const string SpaceMemberAdded      = "chat.space.member.added";
        public const string SpaceMemberRemoved    = "chat.space.member.removed";
        public const string ScheduleEventReminder = "chat.schedule.event.reminder";
        public const string SoloEventCreated      = "chat.schedule.solo.created";
        public const string SoloEventUpdated      = "chat.schedule.solo.updated";
        public const string SoloEventDeleted      = "chat.schedule.solo.deleted";
        public const string RegularEventCreated   = "chat.schedule.regular.created";
        public const string RegularEventUpdated   = "chat.schedule.regular.updated";
        public const string RegularEventDeleted   = "chat.schedule.regular.deleted";
    }

    public static class Schedule
    {
        public const string SpaceCreate             = "event.space.create";
        public const string SpaceDeleted            = "event.space.deleted";
        public const string SpaceMemberRoleChanged  = "event.space.member.role.changed";
        public const string SpaceMemberRemoved      = "event.space.member.removed";
    }
}
