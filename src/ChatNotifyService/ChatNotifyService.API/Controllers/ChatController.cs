using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.API.Helpers;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatNotifyService.API.Controllers;

[Authorize]
[Route("api/space/{spaceId:guid}/chat")]
[ApiController]
public class ChatController(
    IChatService chatService,
    GetUserHelper getUserHelper)
        : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ChatDtoShort>>> GetAllChats([FromRoute] Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var memberId = getUserHelper.GetCurrentUserId();
        var chats = await chatService.GetAllChatsAsync(spaceId, memberId);
        return Ok(chats.Select(c => c.ToShortDto()));
    }
    
    [HttpGet("{chatId:guid}")]
    public async Task<ActionResult<ChatDto>> GetChatById([FromRoute] Guid chatId)
    {
        Guard.AgainstEmptyGuid(chatId);
        var memberId = getUserHelper.GetCurrentUserId();

        var chat = await chatService.GetChatByIdAsync(chatId, memberId);
        return chat == null ? NotFound() : Ok(chat.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<ChatDto>> CreateChat(
        [FromRoute] Guid spaceId, [FromBody] ChatCreateDto chat)
    {
        chat.SpaceId = spaceId;
        var senderGuid = getUserHelper.GetCurrentUserId();
        if (chat.Members.All(m => m.MemberId != senderGuid))
        {
            chat.Members.Add(new MemberCreateDto
            {
                MemberId = senderGuid,
                PermissionLevel = PermissionLevel.Admin
            });
        }
        else
        {
            var senderMember = chat.Members.First(m => m.MemberId == senderGuid);
            senderMember.PermissionLevel = PermissionLevel.Admin;
        }
        
        var createdChat = await chatService.CreateChatAsync(chat);
        return Created(
            new Uri($"chat/{createdChat.Id}", UriKind.Relative),
            createdChat.ToDto());
    }
    
    [HttpPut]
    public async Task<ActionResult<ChatDto?>> UpdateChat([FromBody] ChatDtoShort updatedChat)
    {
        Guard.AgainstNull(updatedChat);
        var memberId = getUserHelper.GetCurrentUserId();
        if(!await getUserHelper.CheckMemberPermissionInChatAsync(updatedChat.Id, PermissionLevel.Admin))
        {
            return Forbid();
        }

        var chat = await chatService.UpdateChatAsync(updatedChat.ToEntity(), memberId);
        return chat == null ? NotFound() : Ok(chat.ToDto());
    }
    
    [HttpDelete("{chatId:guid}")]
    public async Task<IActionResult> DeleteChat([FromRoute] Guid chatId)
    {
        Guard.AgainstEmptyGuid(chatId);
        var memberId = getUserHelper.GetCurrentUserId();
        if(!await getUserHelper.CheckMemberPermissionInChatAsync(chatId, PermissionLevel.Admin))
        {
            return Forbid();
        }
        var deleted = await chatService.DeleteChatAsync(chatId, memberId);
        return deleted ? NoContent() : NotFound();
    }
    
    [HttpGet("{chatId:guid}/members")]
    public async Task<ActionResult<IEnumerable<MemberDto>>> GetChatMembers(
        [FromRoute] Guid spaceId, [FromRoute] Guid chatId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(chatId);
        var members = await chatService.GetChatMembersAsync(spaceId, chatId);
        return Ok(members.Select(m => m.ToDto()));
    }

    [HttpPost("{chatId:guid}/members")]
    public async Task<ActionResult<MemberDto?>> AddMemberToChat(
        [FromRoute] Guid chatId, [FromBody] MemberDtoShort newMember)
    {
        Guard.AgainstEmptyGuid(chatId);
        Guard.AgainstEmptyGuid(newMember.MemberId);
        if (!await getUserHelper.CheckMemberPermissionInChatAsync(chatId, PermissionLevel.Admin))
        {
            return Forbid();
        }
        var member = await chatService.AddMemberToChatAsync(newMember);
        return Ok(member.ToDto());
    }
    
    [HttpPut("{chatId:guid}/members/{memberId:guid}")]
    public async Task<ActionResult<MemberDto?>> UpdateChatMember(
        [FromRoute] Guid chatId, [FromRoute] Guid memberId, [FromBody] MemberDtoShort dto)
    {
        Guard.AgainstEmptyGuid(chatId);
        Guard.AgainstEmptyGuid(memberId);
        Guard.AgainstNull(dto);

        if (!await getUserHelper.CheckMemberPermissionInChatAsync(chatId, PermissionLevel.Admin))
        {
            return Forbid();
        }

        dto.ChatId = chatId;
        dto.MemberId = memberId;
        var updated = await chatService.UpdateChatMemberAsync(dto);
        return updated == null ? NotFound() : Ok(updated.ToDto());
    }

    [HttpDelete("{chatId:guid}/members/{memberId:guid}")]
    public async Task<IActionResult> RemoveMemberFromChat(
        [FromRoute] Guid chatId, [FromRoute] Guid memberId)
    {
        Guard.AgainstEmptyGuid(chatId);
        Guard.AgainstEmptyGuid(memberId);
        
        if (!await getUserHelper.CheckMemberPermissionInChatAsync(chatId, PermissionLevel.Admin))
        {
            return Forbid();
        }
        var removed = await chatService.RemoveMemberFromChatAsync(chatId, memberId);
        return removed ? NoContent() : NotFound();
    }
}
