using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ChatNotifyService.ABS.Models;

public class ChatMember
{
    [BsonRepresentation(BsonType.String)]
    public Guid MemberId { get; set; }

    public DateTime JoinedAt { get; set; }
    
    [BsonRepresentation(BsonType.String)]
    public PermissionLevel PermissionLevel { get; set; }

    [BsonRepresentation(BsonType.String)]
    [BsonIgnoreIfNull]
    public Guid? LastReadMessageId { get; set; }
}

public enum PermissionLevel
{
    Reader    = -1,  // can only read; cannot send messages
    Member    = 0,   // can read and send messages  (legacy: stored as "Member")
    Moderator = 1,   // can delete any message       (legacy: stored as "Moderator")
    Admin     = 2    // full control                 (legacy: stored as "Admin")
}
