using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using ChatNotifyService.ABS.Enums;

namespace ChatNotifyService.ABS.Models;

public class Chat
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [BsonRepresentation(BsonType.String)]
    public Guid SpaceId { get; set; }

    public string Name { get; set; } = String.Empty;

    /// <summary>
    /// Determines chat behaviour and auto-join rules.
    /// Regular – plain chat; General – all new space members join as Member;
    /// Announcement – all new members join as Reader, only Moderator+ can write.
    /// </summary>
    [BsonRepresentation(BsonType.String)]
    public ChatType ChatType { get; set; } = ChatType.Regular;

    public IList<ChatMember> Members { get; set; } = new List<ChatMember>();
}

