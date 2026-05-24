using EventScheduleService.ABS.Dtos;
using EventScheduleService.ABS.Exceptions;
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
public class SoloEventController(
    ISoloEventService soloEventService,
    IMapper<SoloEvent, SoloEventDto> soloEventMapper,
    IGetCurrentUser currentUser)
    : ControllerBase
{
    [HttpGet("all")]
    [ProducesResponseType(typeof(IEnumerable<SoloEventDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<SoloEventDto>>> GetSoloEventsBySpaceAsync(Guid spaceId)
    {
        var events = await soloEventService.GetSoloEventsBySpaceAsync(spaceId);
        return Ok(events.Select(soloEventMapper.ToDto));
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<SoloEventDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IEnumerable<SoloEventDto>>> GetOccurrencesAsync(
        [FromRoute] Guid spaceId,
        [FromQuery] DateTimeOffset from,
        [FromQuery] DateTimeOffset to)
    {
        Guard.AgainstEmptyGuid(spaceId);
        if (from > to) return BadRequest("'from' must be earlier than 'to'.");
        var occurrences = await soloEventService.GetOccurrencesAsync(spaceId, from, to);
        return Ok(occurrences);
    }

    [HttpGet("{eventId:guid}")]
    [ProducesResponseType(typeof(SoloEventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SoloEventDto>> GetSoloEventByIdAsync(Guid eventId)
    {
        var eventItem = await soloEventService.GetSoloEventByIdAsync(eventId);
        return eventItem != null
            ? Ok(soloEventMapper.ToDto(eventItem))
            : NotFound("Solo Event not found.");
    }

    [HttpPost("create")]
    [ProducesResponseType(typeof(SoloEventDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SoloEventDto>> CreateSoloEventAsync([FromRoute] Guid spaceId, [FromBody] SoloEventCreateDto newEvent)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstNull(newEvent);
        var userId = await currentUser.EnsureModeratorAsync(spaceId);
        var createdEvent = await soloEventService.CreateSoloEventAsync(newEvent, userId);
        return StatusCode(StatusCodes.Status201Created, soloEventMapper.ToDto(createdEvent));
    }

    [HttpPut("update")]
    [ProducesResponseType(typeof(SoloEventDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<SoloEventDto>> UpdateSoloEventAsync([FromRoute] Guid spaceId, [FromBody] SoloEventUpdateDto dto)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstNull(dto);
        Guard.AgainstEmptyGuid(dto.Id);

        var userId = await currentUser.EnsureModeratorAsync(spaceId);

        var existing = await soloEventService.GetSoloEventByIdAsync(dto.Id);
        if (existing == null) return NotFound("Solo event not found.");

        var entity = new SoloEvent
        {
            Id          = dto.Id,
            SpaceId     = spaceId,
            CategoryId  = existing.CategoryId,
            SubgroupId  = dto.SubgroupId,
            Title       = dto.Title,
            Description = dto.Description,
            StartDate   = dto.StartDate.UtcDateTime,
            EndDate     = dto.EndDate.UtcDateTime,
            IsYearly    = dto.IsYearly,
            Tags        = dto.TagIds.Select(id => new EventTag { Id = id }).ToList(),
        };

        var result = await soloEventService.UpdateSoloEventAsync(entity, userId);
        return result == null
            ? NotFound("Solo event not found.")
            : Ok(soloEventMapper.ToDto(result));
    }

    [HttpDelete("{eventId:guid}/delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult> DeleteSoloEventAsync([FromRoute] Guid spaceId, Guid eventId)
    {
        var userId = await currentUser.EnsureModeratorAsync(spaceId);
        var success = await soloEventService.DeleteSoloEventAsync(eventId, userId);
        return success ? NoContent() : NotFound("Solo Event not found.");
    }
}
