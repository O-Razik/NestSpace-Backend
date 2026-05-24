using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ChatNotifyService.ABS.Models;

public class SpaceActivityLog
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [BsonRepresentation(BsonType.String)]
    public Guid SpaceId { get; set; }

    [BsonRepresentation(BsonType.String)]
    public Guid MemberId { get; set; }

    public string Type { get; set; } = string.Empty;

    public Dictionary<string, string> Params { get; set; } = new();

    public DateTime Timestamp { get; set; }
}
