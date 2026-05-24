namespace ChatNotifyService.ABS.Dtos;

public class NoteDto
{
    public Guid Id { get; set; }
    public Guid SpaceId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid? SubgroupId { get; set; }
    public Guid AuthorId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public IList<string> Tags { get; set; } = new List<string>();
    public bool IsArchived { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? LastModified { get; set; }
}

public class NoteCreateDto
{
    public Guid SpaceId { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? SubgroupId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public IList<string> Tags { get; set; } = new List<string>();
}

public class NoteUpdateDto
{
    public string? Title { get; set; }
    public string? Content { get; set; }
    public IList<string>? Tags { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? SubgroupId { get; set; }
}

public class FileNoteUpdateDto
{
    public string? FileName { get; set; }
    public IList<string>? Tags { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? SubgroupId { get; set; }
}
