using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.API.Helpers;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatNotifyService.API.Controllers;

/// <summary>
/// Controller for managing notifications for users across all spaces and within specific spaces.
/// </summary>
/// <param name="notificationService"></param>
/// <param name="getUserHelper"></param>
[Authorize]
[ApiController]
[Route("api/")]
public class NotificationController(
    INotificationService notificationService,
    GetUserHelper getUserHelper) : ControllerBase
{
    /// <summary>
    /// Gets a paginated list of all notifications for the authenticated user across all spaces.
    /// </summary>
    /// <param name="page"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    [HttpGet("notifications")]
    public async Task<ActionResult<IEnumerable<NotificationDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var userId = getUserHelper.GetCurrentUserId();
        var notifications = await notificationService.GetNotificationsAsync(userId, page, pageSize);
        return Ok(notifications.Select(n => n.ToDto()));
    }

    /// <summary>
    /// Gets the count of unread notifications for the authenticated user across all spaces.
    /// </summary>
    /// <returns></returns>
    [HttpGet("notifications/unread-count")]
    public async Task<ActionResult<int>> GetUnreadCount()
    {
        var userId = getUserHelper.GetCurrentUserId();
        return Ok(await notificationService.GetUnreadCountAsync(userId));
    }

    /// <summary>
    /// Marks all notifications as read for the authenticated user across all spaces.
    /// </summary>
    /// <returns></returns>
    [HttpPatch("notifications/read-all")]
    public async Task<ActionResult<int>> MarkAllAsRead()
    {
        var userId = getUserHelper.GetCurrentUserId();
        return Ok(await notificationService.MarkAllAsReadAsync(userId));
    }


    /// <summary>
    /// Gets a paginated list of notifications for the authenticated user within a specific space.
    /// </summary>
    /// <param name="spaceId"></param>
    /// <param name="page"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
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

    /// <summary>
    /// Gets the count of unread notifications for the authenticated user within a specific space.
    /// </summary>
    /// <param name="spaceId"></param>
    /// <returns></returns>
    [HttpGet("space/{spaceId:guid}/notifications/unread-count")]
    public async Task<ActionResult<int>> GetUnreadCountBySpace([FromRoute] Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var userId = getUserHelper.GetCurrentUserId();
        return Ok(await notificationService.GetUnreadCountBySpaceAsync(userId, spaceId));
    }

    /// <summary>
    /// Marks all notifications as read for the authenticated user within a specific space.
    /// </summary>
    /// <param name="spaceId"></param>
    /// <returns></returns>
    [HttpPatch("space/{spaceId:guid}/notifications/read-all")]
    public async Task<ActionResult<int>> MarkAllAsReadBySpace([FromRoute] Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var userId = getUserHelper.GetCurrentUserId();
        return Ok(await notificationService.MarkAllAsReadBySpaceAsync(userId, spaceId));
    }

    // --- Shared (single notification) ---

    /// <summary>
    /// Gets a specific notification by its ID for the authenticated user.
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost("notifications")]
    public async Task<ActionResult<NotificationDto>> Create([FromBody] NotificationCreateDto dto)
    {
        Guard.AgainstNull(dto);
        var created = await notificationService.CreateNotificationAsync(dto);
        return Created($"api/notifications/{created.Id}", created.ToDto());
    }

    /// <summary>
    /// Marks a specific notification as read for the authenticated user.
    /// </summary>
    /// <param name="notificationId"></param>
    /// <returns></returns>
    [HttpPatch("notifications/{notificationId:guid}/read")]
    public async Task<IActionResult> MarkAsRead([FromRoute] Guid notificationId)
    {
        var marked = await notificationService.MarkAsReadAsync(notificationId);
        return marked ? NoContent() : NotFound();
    }

    /// <summary>
    /// Deletes a specific notification by its ID for the authenticated user.
    /// </summary>
    /// <param name="notificationId"></param>
    /// <returns></returns>
    [HttpDelete("notifications/{notificationId:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid notificationId)
    {
        var deleted = await notificationService.DeleteNotificationAsync(notificationId);
        return deleted ? NoContent() : NotFound();
    }
}
