using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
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

    public string Content { get; set; }

    public DateTime CreatedAt { get; set; }

    [BsonIgnoreIfNull]
    public DateTime? ModifiedAt { get; set; }

    public bool IsEdited { get; set; }
    
    public bool IsDeleted { get; set; }

    [BsonRepresentation(BsonType.String)]
    [BsonIgnoreIfNull]
    [Column("reply_to_message_id")]
    public Guid? ReplyToMessageId { get; set; }
    
    public List<MessageRead> ReadBy { get; set; } = new();
}
