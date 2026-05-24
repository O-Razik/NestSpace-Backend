using ChatNotifyService.ABS.Enums;

namespace ChatNotifyService.ABS.Dtos;

public class TaskDto
{
    public Guid Id { get; set; }
    public Guid SpaceId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid AuthorId { get; set; }
    public TaskScope Scope { get; set; }
    public Guid? SubgroupId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public WorkTaskStatus Status { get; set; }
    public DateTimeOffset? DueDate { get; set; }
    public IList<SubTaskDto> SubTasks { get; set; } = new List<SubTaskDto>();
    public DateTimeOffset CreatedAt { get; set; }
}

public class SubTaskDto
{
    public string Title { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
}

public class TaskCreateDto
{
    public Guid SpaceId { get; set; }
    public Guid CategoryId { get; set; }
    public TaskScope Scope { get; set; } = TaskScope.Individual;
    public Guid? SubgroupId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTimeOffset? DueDate { get; set; }
    public IList<SubTaskDto> SubTasks { get; set; } = new List<SubTaskDto>();
}

public class TaskUpdateDto
{
    public string? Title { get; set; }
    public string? Content { get; set; }
    public WorkTaskStatus? Status { get; set; }
    public DateTimeOffset? DueDate { get; set; }
    public IList<SubTaskDto>? SubTasks { get; set; }
    public Guid? CategoryId { get; set; }
    public TaskScope? Scope { get; set; }
    public Guid? SubgroupId { get; set; }
}
