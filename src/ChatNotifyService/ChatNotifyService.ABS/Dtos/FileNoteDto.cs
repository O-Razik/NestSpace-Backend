namespace ChatNotifyService.ABS.Dtos;

public class FileNoteDto
{
    public Guid Id { get; set; }
    public Guid SpaceId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid? SubgroupId { get; set; }
    public Guid AuthorId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string StorageUrl { get; set; } = string.Empty;
    public IList<string> Tags { get; set; } = new List<string>();
    public bool IsArchived { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}

public class FileNoteShortDto
{
    public Guid SpaceId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid? SubgroupId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string StorageUrl { get; set; } = string.Empty;
    public IList<string> Tags { get; set; } = new List<string>();
}

public class FileNoteCreateDto
{
    public Guid SpaceId { get; set; }
    public Guid CategoryId { get; set; }
    public Guid? SubgroupId { get; set; }
    public Guid AuthorId { get; set; }
    public Stream File { get; set; } = null!;
    
    public string FileName { get; set; } = string.Empty;
    
    public string ContentType { get; set; } = string.Empty;
    
    public long FileSize { get; set; }
    
    public IList<string> Tags { get; set; } = new List<string>();
}
