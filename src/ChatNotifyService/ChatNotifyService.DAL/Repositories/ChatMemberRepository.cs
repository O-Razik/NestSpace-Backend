using ChatNotifyService.ABS.Exceptions;
using ChatNotifyService.ABS.IHelpers;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.DAL.Data;
using MongoDB.Driver;

namespace ChatNotifyService.DAL.Repositories;

public class ChatMemberRepository(
    ChatNotifyDbContext context,
    IDateTimeProvider dateTimeProvider) : 
    IChatMemberRepository
{
    public async Task<IEnumerable<ChatMember>> GetAllAsync(Guid chatId)
    {
        var members = await context.Chats
            .Find(c => c.Id == chatId)
            .Project(c => c.Members)
            .FirstOrDefaultAsync();

        return members ?? [];
    }

    public async Task<ChatMember?> GetByIdAsync(Guid chatId, Guid memberId)
    {
        var chat = await context.Chats
            .Find(c => c.Id == chatId)
            .FirstOrDefaultAsync();

        return chat?.Members.FirstOrDefault(m => m.MemberId == memberId);
    }

    public async Task<ChatMember> AddMemberToChatAsync(Guid chatId, ChatMember addedMember)
    {
        addedMember.JoinedAt = dateTimeProvider.UtcNow.UtcDateTime;
        var update = Builders<Chat>.Update.Push(c => c.Members, addedMember);

        var result = await context.Chats.UpdateOneAsync(c => c.Id == chatId, update);
        if (result.MatchedCount == 0)
        {
            throw new NotFoundException($"Chat with id {chatId} not found");
        }

        return addedMember;
    }
    
    public async Task<ChatMember?> UpdateChatMemberAsync(Guid chatId, Guid memberId, ChatMember updatedMember)
    {
        var filter = Builders<Chat>.Filter.And(
            Builders<Chat>.Filter.Eq(c => c.Id, chatId),
            Builders<Chat>.Filter.ElemMatch(c => c.Members, m => m.MemberId == memberId)
        );

        var update = Builders<Chat>.Update
            .Set("Members.$.PermissionLevel", updatedMember.PermissionLevel);

        var options = new FindOneAndUpdateOptions<Chat>
        {
            ReturnDocument = ReturnDocument.After,
            Projection = Builders<Chat>.Projection.Include(c => c.Members)
        };

        var updatedChat = await context.Chats.FindOneAndUpdateAsync(filter, update, options);

        if (updatedChat == null)
        {
            throw new NotFoundException($"Chat member with ChatId {chatId} and MemberId {memberId} not found");
        }

        return updatedChat.Members.FirstOrDefault(m => m.MemberId == memberId);
    }

    public async Task<bool> RemoveMemberFromChatAsync(Guid chatId, Guid memberId)
    {
        var update = Builders<Chat>.Update.PullFilter(c => c.Members, m => m.MemberId == memberId);
        var result = await context.Chats.UpdateOneAsync(c => c.Id == chatId, update);
        return result.ModifiedCount > 0;
    }

    public async Task<bool> RemoveMemberFromChatsBySpaceIdAsync(Guid spaceId, Guid memberId)
    {
        var filter = Builders<Chat>.Filter.Eq(c => c.SpaceId, spaceId);
        var update = Builders<Chat>.Update.PullFilter(c => c.Members, m => m.MemberId == memberId);
        var result = await context.Chats.UpdateManyAsync(filter, update);
        return result.ModifiedCount > 0;
    }
}
