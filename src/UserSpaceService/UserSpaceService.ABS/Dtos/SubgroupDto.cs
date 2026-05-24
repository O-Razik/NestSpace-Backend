namespace UserSpaceService.ABS.Dtos;

public class SubgroupDto
{
    public Guid Id { get; set; }

    public Guid SpaceId { get; set; }

    public string Name { get; set; } = string.Empty;
}

public class CreateSubgroupDto
{
    public string Name { get; set; } = string.Empty;
}
