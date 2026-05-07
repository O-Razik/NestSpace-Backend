namespace UserSpaceService.ABS.Dtos;

public class CreateSpaceDto
{
    public Guid CreatorId { get; set; } = Guid.Empty;
    
    public string? AvatarUrl { get; set; }
    
    public string Name { get; set; } = string.Empty;
    
    public IList<Guid> MemberIds { get; } = [];
}
