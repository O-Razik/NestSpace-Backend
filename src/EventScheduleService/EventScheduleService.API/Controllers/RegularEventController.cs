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
public class RegularEventController(
    IRegularEventService regularEventService,
    ISpaceEventSettingsService settingsService,
    IMapper<RegularEvent, RegularEventDto> regularEventMapper,
    IGetCurrentUser currentUser)
    : ControllerBase
{
    [HttpGet("all")]
    [ProducesResponseType(typeof(IEnumerable<RegularEventDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<RegularEventDto>>> GetRegularEventsBySpaceAsync(Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var events = await regularEventService.GetRegularEventsBySpaceAsync(spaceId);
        return Ok(events.Select(regularEventMapper.ToDto));
    }

    [HttpGet("{eventId:guid}")]
    [ProducesResponseType(typeof(RegularEventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RegularEventDto>> GetRegularEventByIdAsync(Guid eventId)
    {
        Guard.AgainstEmptyGuid(eventId);
        var eventItem = await regularEventService.GetRegularEventByIdAsync(eventId);
        return eventItem != null ? 
            Ok(regularEventMapper.ToDto(eventItem)) : 
            NotFound();
    }

    [HttpPost("create")]
    [ProducesResponseType(typeof(RegularEventDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<RegularEventDto>> CreateRegularEventAsync([FromRoute] Guid spaceId, [FromBody] RegularEventCreateDto newRegularEvent)
    {
        Guard.AgainstEmptyGuid(spaceId);
        newRegularEvent.SpaceId = spaceId;
        var userId = await currentUser.EnsureModeratorAsync(spaceId);
        var createdEvent = await regularEventService.CreateRegularEventAsync(newRegularEvent, userId);
        return StatusCode(StatusCodes.Status201Created, regularEventMapper.ToDto(createdEvent));
    }

    [HttpPut("update")]
    [ProducesResponseType(typeof(RegularEventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RegularEventDto>> UpdateRegularEventAsync(
        [FromRoute] Guid spaceId, [FromBody] UpdateRegularEventDto dto)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(dto.Id);
        if (dto.SpaceId != spaceId)
            return BadRequest("SpaceId mismatch.");

        var userId = await currentUser.EnsureModeratorAsync(spaceId);

        var existing = await regularEventService.GetRegularEventByIdAsync(dto.Id);
        if (existing == null) return NotFound("Regular event not found.");

        var entity = new RegularEvent
        {
            Id            = dto.Id,
            SpaceId       = spaceId,
            CategoryId    = dto.CategoryId,
            SubgroupId    = dto.SubgroupId,
            TimeZone      = existing.TimeZone,
            Title         = dto.Title,
            Description   = dto.Description,
            StartTime     = dto.StartTime,
            Duration      = dto.Duration,
            Day           = dto.Day,
            Frequency     = dto.Frequency,
            ReferenceDate = dto.ReferenceDate,
            Tags          = dto.TagIds.Select(id => new EventTag { Id = id }).ToList(),
        };

        var result = await regularEventService.UpdateRegularEventAsync(entity, userId);
        return result == null
            ? NotFound("Regular event not found.")
            : Ok(regularEventMapper.ToDto(result));
    }
    
    [HttpDelete("{eventId:guid}/delete")]
    [ProducesResponseType(typeof(string), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteRegularEventAsync([FromRoute] Guid spaceId, Guid eventId)
    {
        var userId = await currentUser.EnsureModeratorAsync(spaceId);
        var result = await regularEventService.DeleteRegularEventAsync(eventId, userId);
        return result ?
            Ok("Regular event deleted successfully.") :
            NotFound("Regular event not found.");
    }

    [HttpGet("settings")]
    [ProducesResponseType(typeof(SpaceEventSettingsDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<SpaceEventSettingsDto>> GetSettingsAsync(Guid spaceId)
    {
        var settings = await settingsService.GetBySpaceAsync(spaceId);
        return Ok(settings ?? new SpaceEventSettingsDto { SpaceId = spaceId, NumeratorWeekStart = DateTimeOffset.UtcNow });
    }

    [HttpPut("settings")]
    [ProducesResponseType(typeof(SpaceEventSettingsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SpaceEventSettingsDto>> UpsertSettingsAsync(
        [FromRoute] Guid spaceId,
        [FromBody] UpdateSpaceEventSettingsDto dto)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstNull(dto);
        dto.SpaceId = spaceId;
        await currentUser.EnsureModeratorAsync(spaceId);
        var result = await settingsService.UpsertAsync(dto);
        return Ok(result);
    }
}
