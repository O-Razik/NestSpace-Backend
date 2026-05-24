using EventScheduleService.ABS.Dtos;
using EventScheduleService.ABS.IHelpers;
using EventScheduleService.ABS.Models;
using EventScheduleService.ABS.IServices;
using EventScheduleService.BLL.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventScheduleService.API.Controllers;

[Authorize]
[Route("api/space/{spaceId:guid}/[controller]")]
[ApiController]
public class EventController(
    IEventService eventService,
    ISpaceEventSettingsService settingsService,
    IMapper<EventCategory, CategoryDto> categoryMapper,
    IMapper<EventCategory, CategoryShortDto> categoryShortMapper,
    IMapper<EventTag, TagDto> tagMapper,
    IGetCurrentUser currentUser)
    : ControllerBase
{
    [HttpGet("categories")]
    [ProducesResponseType(typeof(IEnumerable<CategoryShortDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<CategoryShortDto>>> GetEventCategoriesBySpaceAsync(Guid spaceId)
    {
        var events = await eventService.GetCategoriesBySpaceAsync(spaceId);
        return Ok(events.Select(categoryShortMapper.ToDto));
    }

    [HttpGet("categories/{eventId:guid}")]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CategoryDto>> GetEventCategoryByIdAsync([FromRoute] Guid spaceId, Guid categoryId)
    {
        Guard.AgainstEmptyGuid(categoryId);
        Guard.AgainstEmptyGuid(spaceId);
        var eventItem = await eventService.GetCategoryByIdAsync(categoryId);
        
        return eventItem != null ?
            Ok(categoryMapper.ToDto(eventItem)) : 
            NotFound("Event not found.");
    }

    [HttpPost("categories")]
    [ProducesResponseType(typeof(CategoryShortDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CategoryDto>> CreateCategoryAsync([FromRoute] Guid spaceId, [FromBody] CategoryCreateDto newCategory)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstNull(newCategory);
        if (newCategory.SpaceId != spaceId)
        {
            return BadRequest("Event's space ID does not match the specified space ID.");
        }
        
        var userId = await currentUser.EnsureModeratorAsync(spaceId);
        var createdEvent = await eventService.CreateCategoryAsync(newCategory, userId);
        return StatusCode(StatusCodes.Status201Created, categoryShortMapper.ToDto(createdEvent));
    }

    [HttpPut("categories")]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CategoryDto>> UpdateCategoryAsync([FromRoute] Guid spaceId, [FromBody] CategoryShortDto updatedCategory)
    {
        Guard.AgainstNull(updatedCategory);
        Guard.AgainstEmptyGuid(updatedCategory.Id);
        var userId = await currentUser.EnsureModeratorAsync(spaceId);
        var result = await eventService.UpdateCategoryAsync(categoryShortMapper.ToEntity(updatedCategory), userId);
        return result != null ? Ok(categoryMapper.ToDto(result)) : NotFound("Event not found.");
    }

    [HttpDelete("categories/{eventId:guid}")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> DeleteCategoryAsync(Guid spaceId, Guid eventId)
    {
        Guard.AgainstEmptyGuid(eventId);
        var userId = await currentUser.EnsureModeratorAsync(spaceId);
        var result = await eventService.DeleteCategoryAsync(eventId, userId);
        return result ? NoContent() : NotFound("Event not found.");
    }
    
    [HttpGet("tags")]
    [ProducesResponseType(typeof(IEnumerable<TagDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<TagDto>>> GetTagsBySpaceAsync(Guid spaceId)
    {
        var markers = await eventService.GetTagsBySpaceAsync(spaceId);
        return Ok(markers.Select(tagMapper.ToDto));
    }
    
    [HttpGet("tags/{markerId:guid}")]
    [ProducesResponseType(typeof(TagDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TagDto>> GetTagByIdAsync(Guid tagId)
    {
        var marker = await eventService.GetTagByIdAsync(tagId);
        return marker != null ? Ok(tagMapper.ToDto(marker)) : NotFound("Marker not found.");
    }

    [HttpPost("tags")]
    [ProducesResponseType(typeof(TagDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TagDto>> CreateTagAsync([FromRoute] Guid spaceId, [FromBody] CreateTagDto newTag)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstNull(newTag);
        if (newTag.SpaceId != spaceId)
        {
            return BadRequest("Tag's space ID does not match the specified space ID.");
        }
        
        var userId = await currentUser.EnsureModeratorAsync(spaceId);
        var createdTag = await eventService.CreateTagAsync(newTag, userId);
        return StatusCode(StatusCodes.Status201Created, tagMapper.ToDto(createdTag));
    }

    [HttpPut("tags")]
    [ProducesResponseType(typeof(TagDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<TagDto>> UpdateTagAsync(Guid spaceId, [FromBody] TagDto updatedTag)
    {
        Guard.AgainstEmptyGuid(updatedTag.Id);
        var userId = await currentUser.EnsureModeratorAsync(spaceId);
        var result = await eventService.UpdateTagAsync(tagMapper.ToEntity(updatedTag), userId);
        return result != null ? Ok(tagMapper.ToDto(result)) : NotFound("Marker not found.");
    }

    [HttpDelete("tags/{markerId:guid}")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<bool>> DeleteTagAsync(Guid spaceId, Guid tagId)
    {
        Guard.AgainstEmptyGuid(tagId);
        var userId = await currentUser.EnsureModeratorAsync(spaceId);
        var result = await eventService.DeleteTagAsync(tagId, userId);
        return result ? NoContent() : NotFound("Tag not found.");
    }


    [HttpGet("settings")]
    [ProducesResponseType(typeof(SpaceEventSettingsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SpaceEventSettingsDto>> GetSettingsAsync([FromRoute] Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var settings = await settingsService.GetBySpaceAsync(spaceId);
        return Ok(settings ?? new SpaceEventSettingsDto { SpaceId = spaceId, NumeratorWeekStart = DateTimeOffset.UtcNow });
    }

    [HttpPut("settings")]
    [ProducesResponseType(typeof(SpaceEventSettingsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SpaceEventSettingsDto>> UpsertSettingsAsync(
        [FromRoute] Guid spaceId,
        [FromBody] UpdateSpaceEventSettingsDto dto)
    {
        Guard.AgainstEmptyGuid(spaceId);
        dto.SpaceId = spaceId;
        await currentUser.EnsureModeratorAsync(spaceId);
        var result = await settingsService.UpsertAsync(dto);
        return Ok(result);
    }

}
