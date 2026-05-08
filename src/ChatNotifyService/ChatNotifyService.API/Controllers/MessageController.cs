using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.API.Helpers;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatNotifyService.API.Controllers;

[Authorize]
[Route("api/space/{spaceId:guid}/chat/{chatId:guid}/messages")]
[ApiController]
public class MessageController(
    IMessageService messageService,
    GetUserHelper getUserHelper) : ControllerBase
{
    [HttpGet("all")]
    public async Task<ActionResult<IEnumerable<MessageDtoShort>>> GetMessagesAll(
        [FromRoute] Guid chatId,
        [FromQuery] int pageNumber,
        [FromQuery] int pageSize)
    {
        Guard.AgainstEmptyGuid(chatId);
        Guard.AgainstNegativeOrZero(pageNumber);
        Guard.AgainstNegativeOrZero(pageSize);
        var messages = await messageService.GetAllMessagesAsync(chatId, pageNumber, pageSize);
        return Ok(messages.Select(m => m.ToShortDto()));
    }

    [HttpGet("recent")]
    public async Task<ActionResult<IEnumerable<MessageDtoShort>>> GetRecentMessages(
        [FromRoute] Guid chatId,
        [FromQuery] int count)
    {
        Guard.AgainstEmptyGuid(chatId);
        Guard.AgainstNegativeOrZero(count);
        var messages = await messageService.GetRecentMessagesAsync(chatId, count);
        return Ok(messages.Select(m => m.ToShortDto()));
    }

    [HttpGet("unread")]
    public async Task<ActionResult<IEnumerable<MessageDtoShort>>> GetUnreadMessages(
        [FromRoute] Guid chatId)
    {
        Guard.AgainstEmptyGuid(chatId);
        var userId = getUserHelper.GetCurrentUserId();
        var messages = await messageService.GetUnreadMessagesAsync(chatId, userId);
        return Ok(messages.Select(m => m.ToShortDto()));
    }

    [HttpGet("{messageId:guid}")]
    public async Task<ActionResult<MessageDto>> GetMessageById([FromRoute] Guid messageId)
    {
        Guard.AgainstEmptyGuid(messageId);
        var message = await messageService.GetMessageByIdAsync(messageId);
        return message is null ? NotFound() : Ok(message.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<MessageDto>> SendMessage(
        [FromRoute] Guid chatId,
        [FromBody] MessageCreateDto createDto)
    {
        Guard.AgainstEmptyGuid(chatId);
        Guard.AgainstNull(createDto);
        createDto.SenderId = getUserHelper.GetCurrentUserId();
        createDto.ChatId = chatId;

        var created = await messageService.SendMessageAsync(createDto);
        return Created($"api/space/chat/{chatId}/messages/{created.Id}", created.ToDto());
    }

    [HttpPut("{messageId:guid}")]
    public async Task<ActionResult<MessageDto>> EditMessage(
        [FromRoute] Guid chatId,
        [FromRoute] Guid messageId,
        [FromBody] MessageDto updateDto)
    {
        Guard.AgainstEmptyGuid(chatId);
        Guard.AgainstEmptyGuid(messageId);
        Guard.AgainstNull(updateDto);

        updateDto.Id = messageId;
        updateDto.ChatId = chatId;
        updateDto.SenderId = getUserHelper.GetCurrentUserId();

        var updated = await messageService.EditMessageAsync(updateDto.ToEntity());
        return updated is null ? NotFound() : Ok(updated.ToDto());
    }

    [HttpPost("{messageId:guid}/read")]
    public async Task<IActionResult> MarkMessageAsRead([FromRoute] Guid messageId)
    {
        Guard.AgainstEmptyGuid(messageId);
        var userId = getUserHelper.GetCurrentUserId();
        await messageService.MarkMessageAsReadAsync(messageId, userId);
        return NoContent();
    }

    [HttpPost("reads")]
    public async Task<ActionResult<object>> MarkMessagesAsRead(
        [FromRoute] Guid chatId,
        [FromQuery] DateTime upToTime)
    {
        Guard.AgainstEmptyGuid(chatId);
        var userId = getUserHelper.GetCurrentUserId();
        var reads = await messageService.MarkMessagesAsReadAsync(chatId, userId, upToTime);
        return Ok(new { Count = reads?.Count() ?? 0, UpTo = upToTime });
    }

    [HttpDelete("{messageId:guid}")]
    public async Task<IActionResult> DeleteMessage([FromRoute] Guid messageId)
    {
        Guard.AgainstEmptyGuid(messageId);
        var deleted = await messageService.DeleteMessageAsync(messageId);
        return deleted ? NoContent() : NotFound();
    }
}
