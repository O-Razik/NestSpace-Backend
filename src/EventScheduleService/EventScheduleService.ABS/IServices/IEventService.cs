using EventScheduleService.ABS.Dtos;
using EventScheduleService.ABS.Models;

namespace EventScheduleService.ABS.IServices;

public interface IEventService
{
    Task<IEnumerable<EventCategory>> GetCategoriesBySpaceAsync(Guid spaceId);

    Task<EventCategory?> GetCategoryByIdAsync(Guid eventId);

    Task<EventCategory> CreateCategoryAsync(CategoryCreateDto newCategory, Guid initiatorId);

    Task<EventCategory?> UpdateCategoryAsync(EventCategory updatedCategory, Guid initiatorId);

    Task<bool> DeleteCategoryAsync(Guid eventId, Guid initiatorId);

    Task<bool> DeleteCategoryBySpaceIdAsync(Guid spaceId);

    Task<IEnumerable<EventTag>> GetTagsBySpaceAsync(Guid spaceId);

    Task<EventTag?> GetTagByIdAsync(Guid markerId);

    Task<EventTag> CreateTagAsync(CreateTagDto newTag, Guid initiatorId);

    Task<EventTag?> UpdateTagAsync(EventTag updatedTag, Guid initiatorId);

    Task<bool> DeleteTagAsync(Guid tagId, Guid initiatorId);

    Task<bool> DeleteTagBySpaceIdAsync(Guid spaceId);
}
