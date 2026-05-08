using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ChatNotifyService.ABS.Models;

public class Message
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [BsonRepresentation(BsonType.String)]
    public Guid ChatId { get; set; }

    [BsonRepresentation(BsonType.String)]
    public Guid SenderId { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    [BsonIgnoreIfNull]
    public DateTime? ModifiedAt { get; set; }

    public bool IsEdited { get; set; }
    
    public bool IsDeleted { get; set; }

    [BsonRepresentation(BsonType.String)]
    [BsonIgnoreIfNull]
    public Guid? ReplyToMessageId { get; set; }
    
    public IList<MessageRead> ReadBy { get; set; } = new List<MessageRead>();
}

public class MessageRead
{
    [BsonRepresentation(BsonType.String)]
    public Guid ReaderId { get; set; }
    
    public DateTime ReadAt { get; set; }
}