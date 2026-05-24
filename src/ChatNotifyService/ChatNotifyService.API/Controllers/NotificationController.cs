using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.API.Helpers;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatNotifyService.API.Controllers;

[Authorize]
[ApiController]
[Route("api/")]
public class NotificationController(
    INotificationService notificationService,
    GetUserHelper getUserHelper) : ControllerBase
{
    [HttpGet("notifications")]
    public async Task<ActionResult<IEnumerable<NotificationDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var userId = getUserHelper.GetCurrentUserId();
        var notifications = await notificationService.GetNotificationsAsync(userId, page, pageSize);
        return Ok(notifications.Select(n => n.ToDto()));
    }

    [HttpGet("notifications/unread-count")]
    public async Task<ActionResult<int>> GetUnreadCount()
    {
        var userId = getUserHelper.GetCurrentUserId();
        return Ok(await notificationService.GetUnreadCountAsync(userId));
    }

    [HttpPatch("notifications/read-all")]
    public async Task<ActionResult<int>> MarkAllAsRead()
    {
        var userId = getUserHelper.GetCurrentUserId();
        return Ok(await notificationService.MarkAllAsReadAsync(userId));
    }


    [HttpGet("space/{spaceId:guid}/notifications")]
    public async Task<ActionResult<IEnumerable<NotificationDto>>> GetBySpace(
        [FromRoute] Guid spaceId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var userId = getUserHelper.GetCurrentUserId();
        var notifications = await notificationService.GetNotificationsBySpaceAsync(userId, spaceId, page, pageSize);
        return Ok(notifications.Select(n => n.ToDto()));
    }

    [HttpGet("space/{spaceId:guid}/notifications/unread-count")]
    public async Task<ActionResult<int>> GetUnreadCountBySpace([FromRoute] Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var userId = getUserHelper.GetCurrentUserId();
        return Ok(await notificationService.GetUnreadCountBySpaceAsync(userId, spaceId));
    }

    [HttpPatch("space/{spaceId:guid}/notifications/read-all")]
    public async Task<ActionResult<int>> MarkAllAsReadBySpace([FromRoute] Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var userId = getUserHelper.GetCurrentUserId();
        return Ok(await notificationService.MarkAllAsReadBySpaceAsync(userId, spaceId));
    }


    [HttpPost("notifications")]
    public async Task<ActionResult<NotificationDto>> Create([FromBody] NotificationCreateDto dto)
    {
        Guard.AgainstNull(dto);
        var created = await notificationService.CreateNotificationAsync(dto);
        return Created(new Uri($"api/notifications/{created.Id}", UriKind.Relative), created.ToDto());
    }

    [HttpPatch("notifications/{notificationId:guid}/read")]
    public async Task<IActionResult> MarkAsRead([FromRoute] Guid notificationId)
    {
        var marked = await notificationService.MarkAsReadAsync(notificationId);
        return marked ? NoContent() : NotFound();
    }

    [HttpDelete("notifications/{notificationId:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid notificationId)
    {
        var deleted = await notificationService.DeleteNotificationAsync(notificationId);
        return deleted ? NoContent() : NotFound();
    }
}
