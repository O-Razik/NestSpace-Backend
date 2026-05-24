using EventScheduleService.ABS.Dtos;
using EventScheduleService.ABS.IHelpers;
using EventScheduleService.ABS.Models;
using NestSpace.Contracts.Json;

namespace EventScheduleService.BLL.Mappers;

public class SoloEventMapper(
    TagMapper tagMapper
) : IMapper<SoloEvent, SoloEventDto>, IEntityMapper<SoloEvent, SoloEventCreateDto>
{
    public SoloEventDto ToDto(SoloEvent source)
    {
        return new SoloEventDto
        {
            Id = source.Id,
            SpaceId = source.SpaceId,
            CategoryId = source.CategoryId,
            SubgroupId = source.SubgroupId,
            Title = source.Title,
            Description = source.Description,
            StartDate = source.StartDate.ToUtcOffset(),
            EndDate = source.EndDate.ToUtcOffset(),
            IsYearly = source.IsYearly,
            Tags = source.Tags.Select(tagMapper.ToDto).ToList()
        };
    }

    public SoloEvent ToEntity(SoloEventDto dto)
    {
        return new SoloEvent
        {
            Id = dto.Id,
            SpaceId = dto.SpaceId,
            CategoryId = dto.CategoryId,
            SubgroupId = dto.SubgroupId,
            Title = dto.Title,
            Description = dto.Description,
            StartDate = dto.StartDate.ToUtcDateTime(),
            EndDate = dto.EndDate.ToUtcDateTime(),
            IsYearly = dto.IsYearly,
            Tags = dto.Tags.Select(tagMapper.ToEntity).ToList()
        };
    }

    public SoloEvent ToEntity(SoloEventCreateDto dto)
    {
        return new SoloEvent
        {
            Id = Guid.NewGuid(),
            SpaceId = dto.SpaceId,
            CategoryId = dto.CategoryId,
            SubgroupId = dto.SubgroupId,
            Title = dto.Title,
            Description = dto.Description,
            StartDate = dto.StartDate.ToUtcDateTime(),
            EndDate = dto.EndDate.ToUtcDateTime(),
            IsYearly = dto.IsYearly,
            Tags = dto.Tags.Select(tagMapper.ToEntity).ToList()
        };
    }
}
