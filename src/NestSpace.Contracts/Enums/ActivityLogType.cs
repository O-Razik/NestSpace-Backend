namespace NestSpace.Contracts.Enums;

public static class ActivityLogType
{
    public const string SpaceCreated         = "SpaceCreated";
    public const string SpaceUpdated         = "SpaceUpdated";
    public const string SpaceRoleCreated     = "SpaceRoleCreated";
    public const string SpaceRoleUpdated     = "SpaceRoleUpdated";
    public const string SpaceRoleDeleted     = "SpaceRoleDeleted";
    public const string MemberAdded          = "MemberAdded";
    public const string MemberUpdated        = "MemberUpdated";
    public const string MemberRemoved        = "MemberRemoved";

    public const string ChatCreated          = "ChatCreated";
    public const string ChatUpdated          = "ChatUpdated";
    public const string ChatDeleted          = "ChatDeleted";

    public const string SoloEventCreated     = "SoloEventCreated";
    public const string SoloEventUpdated     = "SoloEventUpdated";
    public const string SoloEventDeleted     = "SoloEventDeleted";
    public const string RegularEventCreated  = "RegularEventCreated";
    public const string RegularEventUpdated  = "RegularEventUpdated";
    public const string RegularEventDeleted  = "RegularEventDeleted";

    public const string CategoryCreated      = "EventCategoryCreated";
    public const string CategoryUpdated      = "EventCategoryUpdated";
    public const string CategoryDeleted      = "EventCategoryDeleted";

    public const string TagCreated           = "EventTagCreated";
    public const string TagUpdated           = "EventTagUpdated";
    public const string TagDeleted           = "EventTagDeleted";

    public const string NoteCreated          = "NoteCreated";
    public const string NoteUpdated          = "NoteUpdated";
    public const string NoteDeleted          = "NoteDeleted";
    public const string NoteArchived         = "NoteArchived";
    public const string NoteUnarchived       = "NoteUnarchived";

    public const string TaskCreated          = "TaskCreated";
    public const string TaskUpdated          = "TaskUpdated";
    public const string TaskDeleted          = "TaskDeleted";

    public const string FileNoteUploaded     = "FileNoteUploaded";
    public const string FileNoteDeleted     = "FileNoteDeleted";

    public const string SubgroupCreated      = "SubgroupCreated";
    public const string SubgroupDeleted      = "SubgroupDeleted";
}
