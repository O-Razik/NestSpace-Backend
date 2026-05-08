using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ChatNotifyService.ABS.Models;

public class TaskItem
{
    [BsonId]
    [BsonRepresentation(BsonType.String)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [BsonRepresentation(BsonType.String)]
    public Guid SpaceId { get; set; }

    public string Title { get; set; } = string.Empty;
    
    public string Content { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.String)]
    public TaskStatus Status { get; set; } = TaskStatus.ToDo;

    [BsonIgnoreIfNull]
    public DateTime? DueDate { get; set; }

    [BsonRepresentation(BsonType.String)]
    public IList<Guid> AssigneeIds { get; set; } = new List<Guid>();

    public IList<SubTask> SubTasks { get; set; } = new List<SubTask>();

    public DateTime CreatedAt { get; set; }
}

public class SubTask
{
    public string Title { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }
}

public enum TaskStatus
{
    ToDo = 0,
    InProgress = 1,
    Done = 2
}