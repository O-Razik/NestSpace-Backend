using EventScheduleService.ABS.Dtos;
using EventScheduleService.ABS.Models;
using EventScheduleService.ABS.IRepositories;
using EventScheduleService.ABS.IServices;
using EventScheduleService.BLL.Helpers;
using EventScheduleService.BLL.RabbitMQ;
using NestSpace.Contracts.Enums;

namespace EventScheduleService.BLL.Services;

public class EventService(
    IEventCategoryRepository categoryRepository,
    IEventTagRepository tagRepository,
    SpaceLogPublish logPublish
    ) : IEventService
{
    public async Task<IEnumerable<EventCategory>> GetCategoriesBySpaceAsync(Guid spaceId)
    {
        return await categoryRepository.GetBySpaceAsync(spaceId);
    }

    public async Task<EventCategory?> GetCategoryByIdAsync(Guid eventId)
    {
        return await categoryRepository.GetByIdAsync(eventId);
    }

    public async Task<EventCategory> CreateCategoryAsync(CategoryCreateDto newCategory, Guid initiatorId)
    {
        Guard.AgainstNull(newCategory);

        var result = await categoryRepository
            .AddAsync(newCategory.SpaceId, newCategory.Title, newCategory.Description, newCategory.Color, newCategory.Icon);

        await logPublish.PublishSpaceActivityLogAsync(
            newCategory.SpaceId, initiatorId,
            ActivityLogType.CategoryCreated,
            new Dictionary<string, string>
            {
                ["title"]      = newCategory.Title,
                ["categoryId"] = result.Id.ToString()
            });

        return result;
    }

    public async Task<EventCategory?> UpdateCategoryAsync(EventCategory updatedCategory, Guid initiatorId)
    {
        Guard.AgainstNull(updatedCategory);
        var result = await categoryRepository.UpdateAsync(updatedCategory);

        if (result != null)
        {
            await logPublish.PublishSpaceActivityLogAsync(
                updatedCategory.SpaceId, initiatorId,
                ActivityLogType.CategoryUpdated,
                new Dictionary<string, string>
                {
                    ["title"]      = updatedCategory.Title,
                    ["categoryId"] = updatedCategory.Id.ToString()
                });
        }

        return result;
    }

    public async Task<bool> DeleteCategoryAsync(Guid eventId, Guid initiatorId)
    {
        var existing = await categoryRepository.GetByIdAsync(eventId);
        var result = await categoryRepository.DeleteAsync(eventId);

        if (result && existing != null)
        {
            await logPublish.PublishSpaceActivityLogAsync(
                existing.SpaceId, initiatorId,
                ActivityLogType.CategoryDeleted,
                new Dictionary<string, string>
                {
                    ["title"]      = existing.Title,
                    ["categoryId"] = existing.Id.ToString()
                });
        }

        return result;
    }

    public async Task<bool> DeleteCategoryBySpaceIdAsync(Guid spaceId)
    {
        return await categoryRepository.DeleteBySpaceIdAsync(spaceId);
    }

    public async Task<IEnumerable<EventTag>> GetTagsBySpaceAsync(Guid spaceId)
    {
        return await tagRepository.GetBySpaceAsync(spaceId);
    }

    public async Task<EventTag?> GetTagByIdAsync(Guid markerId)
    {
        return await tagRepository.GetByIdAsync(markerId);
    }

    public async Task<EventTag> CreateTagAsync(CreateTagDto newTag, Guid initiatorId)
    {
        Guard.AgainstNull(newTag);
        var result = await tagRepository
            .AddAsync(newTag.SpaceId, newTag.Title, newTag.Color);

        await logPublish.PublishSpaceActivityLogAsync(
            newTag.SpaceId, initiatorId,
            ActivityLogType.TagCreated,
            new Dictionary<string, string>
            {
                ["title"] = newTag.Title,
                ["tagId"] = result.Id.ToString()
            });

        return result;
    }

    public async Task<EventTag?> UpdateTagAsync(EventTag updatedTag, Guid initiatorId)
    {
        Guard.AgainstNull(updatedTag);

        var result = await tagRepository.UpdateAsync(updatedTag);

        if (result != null)
        {
            await logPublish.PublishSpaceActivityLogAsync(
                updatedTag.SpaceId, initiatorId,
                ActivityLogType.TagUpdated,
                new Dictionary<string, string>
                {
                    ["title"] = updatedTag.Title,
                    ["tagId"] = updatedTag.Id.ToString()
                });
        }

        return result;
    }

    public async Task<bool> DeleteTagAsync(Guid tagId, Guid initiatorId)
    {
        var existing = await tagRepository.GetByIdAsync(tagId);
        var result = await tagRepository.DeleteAsync(tagId);

        if (result && existing != null)
        {
            await logPublish.PublishSpaceActivityLogAsync(
                existing.SpaceId, initiatorId,
                ActivityLogType.TagDeleted,
                new Dictionary<string, string>
                {
                    ["title"] = existing.Title,
                    ["tagId"] = existing.Id.ToString()
                });
        }
        return result;
    }

    public async Task<bool> DeleteTagBySpaceIdAsync(Guid spaceId)
    {
        return await tagRepository.DeleteBySpaceIdAsync(spaceId);
    }
}
