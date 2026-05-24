using UserSpaceService.ABS.Dtos;
using UserSpaceService.ABS.Models;

namespace UserSpaceService.BLL.Mappers;

public static class SubgroupMapper
{
    public static SubgroupDto ToDto(this Subgroup entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return new SubgroupDto
        {
            Id = entity.Id,
            SpaceId = entity.SpaceId,
            Name = entity.Name,
        };
    }
}
