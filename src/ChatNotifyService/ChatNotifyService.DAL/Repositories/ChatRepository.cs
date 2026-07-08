using ChatNotifyService.ABS.Enums;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.DAL.Data;
using MongoDB.Driver;

namespace ChatNotifyService.DAL.Repositories;

public class ChatRepository(ChatNotifyDbContext context) : IChatRepository
{
    public async Task<IEnumerable<Chat>> GetAllAsync(Guid spaceId, Guid memberId)
    {
        return await context.Chats
            .Find(c =>
                c.SpaceId == spaceId &&
                c.Members.Any(m => m.MemberId == memberId))
            .ToListAsync();
    }

    public async Task<IEnumerable<Chat>> GetAutoJoinChatsAsync(Guid spaceId)
    {
        return await context.Chats
            .Find(c => c.SpaceId == spaceId &&
                       (c.ChatType == ChatType.General || c.ChatType == ChatType.Announcement))
            .ToListAsync();
    }

    public async Task<Chat?> GetByIdAsync(Guid chatId, Guid memberId)
    {
        return await context.Chats
            .Find(c =>
                c.Id == chatId &&
                c.Members.Any(m => m.MemberId == memberId))
            .FirstOrDefaultAsync();
    }

    public async Task<Chat?> GetRawByIdAsync(Guid chatId)
    {
        return await context.Chats
            .Find(c => c.Id == chatId)
            .FirstOrDefaultAsync();
    }

    public async Task<Chat> CreateAsync(Chat chat)
    {
        await context.Chats.InsertOneAsync(chat);
        return chat;
    }

    public async Task<Chat?> UpdateAsync(Chat chat)
    {
        var updateDefinition = Builders<Chat>.Update
            .Set(c => c.Name, chat.Name)
            .Set(c => c.ChatType, chat.ChatType);

        var options = new FindOneAndUpdateOptions<Chat>
        {
            ReturnDocument = ReturnDocument.After
        };

        return await context.Chats.FindOneAndUpdateAsync(
            c => c.Id == chat.Id,
            updateDefinition,
            options);
    }

    public async Task<bool> DeleteAsync(Guid spaceId, Guid chatId)
    {        
        var chat = await context.Chats
            .Find(c => c.Id == chatId && c.SpaceId == spaceId)
            .FirstOrDefaultAsync();

        if (chat != null)
        {
            var result = await context.Chats.DeleteOneAsync(c => c.Id == chat.Id);
            return result.DeletedCount > 0;
        }

        return false;
    }

    public async Task<bool> DeleteBySpaceIdAsync(Guid spaceId)
    {
        var result = await context.Chats.DeleteManyAsync(c => c.SpaceId == spaceId);
        return result.DeletedCount > 0;
    }
}
