using System.ComponentModel.DataAnnotations.Schema;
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
    Member = 0,
    Moderator = 1,
    Admin = 2
}
