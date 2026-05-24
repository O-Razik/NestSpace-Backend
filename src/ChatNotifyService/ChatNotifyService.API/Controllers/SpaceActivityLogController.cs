using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.BLL.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatNotifyService.API.Controllers;

[Authorize]
[Route("api/space/{spaceId:guid}/activity-logs")]
[ApiController]
public class SpaceActivityLogController(
    ISpaceActivityLogService activityLogService) : ControllerBase
{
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
        return Ok(logs);
    }
}
