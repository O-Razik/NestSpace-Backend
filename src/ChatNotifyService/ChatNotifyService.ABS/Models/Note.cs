using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ChatNotifyService.ABS.Models;

public class Note
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [BsonRepresentation(BsonType.String)]
    public Guid SpaceId { get; set; }

    [BsonRepresentation(BsonType.String)]
    public Guid AuthorId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public IList<string> Tags { get; set; } = new List<string>();

    public bool IsArchived { get; set; }

    public DateTime CreatedAt { get; set; }

    [BsonIgnoreIfNull]
    public DateTime? LastModified { get; set; }
}
