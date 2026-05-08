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
    
    public string Type { get; set; } = String.Empty;

    public string Description { get; set; } = String.Empty;

    public DateTime Timestamp { get; set; }
}