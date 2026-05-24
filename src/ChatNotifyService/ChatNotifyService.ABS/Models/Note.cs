using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ChatNotifyService.ABS.Models;

public abstract class NoteBase
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();
    
    [BsonRepresentation(BsonType.String)]
    public Guid SpaceId { get; set; }

    [BsonRepresentation(BsonType.String)]
    public Guid CategoryId { get; set; }

    [BsonIgnoreIfNull]
    [BsonRepresentation(BsonType.String)]
    public Guid? SubgroupId { get; set; }

    [BsonRepresentation(BsonType.String)]
    public Guid AuthorId { get; set; }

    public IList<string> Tags { get; set; } = new List<string>();

    public bool IsArchived { get; set; }

    public DateTime CreatedAt { get; set; }
}

public class SimpleNote : NoteBase
{
    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    [BsonIgnoreIfNull]
    public DateTime? LastModified { get; set; }
}

public class FileNote : NoteBase
{

    public string FileName { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSize { get; set; }

    public string StorageUrl { get; set; } = string.Empty;
}

