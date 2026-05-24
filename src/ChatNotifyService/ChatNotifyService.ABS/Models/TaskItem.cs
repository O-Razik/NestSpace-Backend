using ChatNotifyService.ABS.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ChatNotifyService.ABS.Models;

[BsonIgnoreExtraElements]
public class TaskItem
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [BsonRepresentation(BsonType.String)]
    public Guid SpaceId { get; set; }

    [BsonRepresentation(BsonType.String)]
    public Guid CategoryId { get; set; }

    [BsonRepresentation(BsonType.String)]
    public Guid AuthorId { get; set; }

    [BsonRepresentation(BsonType.String)]
    public TaskScope Scope { get; set; } = TaskScope.Individual;

    [BsonIgnoreIfNull]
    [BsonRepresentation(BsonType.String)]
    public Guid? SubgroupId { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.String)]
    public WorkTaskStatus Status { get; set; } = WorkTaskStatus.ToDo;

    [BsonIgnoreIfNull]
    public DateTime? DueDate { get; set; }

    public IList<SubTask> SubTasks { get; set; } = new List<SubTask>();

    public DateTime CreatedAt { get; set; }
}

[BsonIgnoreExtraElements]
public class SubTask
{
    public string Title { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }
}
