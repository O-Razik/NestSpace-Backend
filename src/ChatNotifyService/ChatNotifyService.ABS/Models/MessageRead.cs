using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ChatNotifyService.ABS.Models;

public class MessageRead
{
    [BsonRepresentation(BsonType.String)]
    public Guid ReaderId { get; set; }
    
    public DateTime ReadAt { get; set; }
}
