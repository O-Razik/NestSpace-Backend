using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatNotifyService.API.Controllers;

/// <summary>
/// Controller for managing activity logs within a space, allowing retrieval of paginated activity logs for a specific space.
/// </summary>
/// <param name="activityLogService"></param>
[Authorize]
[Route("api/space/{spaceId:guid}/activity-logs")]
[ApiController]
public class SpaceActivityLogController(
    ISpaceActivityLogService activityLogService) : ControllerBase
{
    /// <summary>
    /// Gets a paginated list of activity logs for a specific space.
    /// /// </summary>
    /// <param name="spaceId"></param>
    /// <param name="page"></param>
    /// <param name="amount"></param>
    /// <returns></returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<SpaceActivityLogDto>>> GetActivityLogs(
        [FromRoute] Guid spaceId,
        [FromQuery] int page,
        [FromQuery] int amount)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstNegativeOrZero(page);
        Guard.AgainstNegativeOrZero(amount);
        var logs = await activityLogService.GetActivityLogsBySpaceAsync(spaceId, page, amount);
        return Ok(logs.Select(l => l.ToDto()));
    }
}
