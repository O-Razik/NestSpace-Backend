namespace ChatNotifyService.ABS.Enums;

/// <summary>
/// Defines the type and membership behaviour of a chat channel.
/// </summary>
public enum ChatType
{
    /// <summary>Regular chat – manual member management, no restrictions.</summary>
    Regular = 0,

    /// <summary>
    /// General chat – every new space member is automatically added as a Member.
    /// </summary>
    General = 1,

    /// <summary>
    /// Announcement chat – every new space member is automatically added as a Reader.
    /// Only Moderators and Admins can send messages.
    /// </summary>
    Announcement = 2,
}
