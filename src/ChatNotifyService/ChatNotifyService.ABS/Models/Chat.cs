using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ChatNotifyService.ABS.Models;

public class Chat
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [BsonRepresentation(BsonType.String)]
    public Guid SpaceId { get; set; }

    public string Name { get; set; } = String.Empty;

    public IList<ChatMember> Members { get; set; } = new List<ChatMember>();
}

