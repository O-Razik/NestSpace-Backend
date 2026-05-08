using ChatNotifyService.ABS.Exceptions;
using ChatNotifyService.ABS.IHelpers;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.Models; // Ваш простір імен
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
        // Знаходимо чат і повертаємо його масив Members.
        // Проекція (Project) дозволяє не тягнути з бази повідомлення чи назву, а тільки учасників.
        var members = await context.Chats
            .Find(c => c.Id == chatId)
            .Project(c => c.Members)
            .FirstOrDefaultAsync();

        return members ?? new List<ChatMember>();
    }

    public async Task<ChatMember?> GetByIdAsync(Guid chatId, Guid memberId)
    {
        var chat = await context.Chats
            .Find(c => c.Id == chatId)
            .Project(c => c.Members)
            .FirstOrDefaultAsync();

        // Шукаємо конкретного учасника вже в оперативній пам'яті (оскільки масив невеликий)
        return chat?.FirstOrDefault(m => m.MemberId == memberId); // Або m.MemberId, залежить від вашої моделі
    }

    public async Task<ChatMember> AddMemberToChatAsync(Guid chatId, ChatMember addedMember)
    {
        addedMember.JoinedAt = dateTimeProvider.UtcNow.DateTime;

        // Оператор $push додає новий елемент у масив Members на рівні бази даних
        var update = Builders<Chat>.Update.Push(c => c.Members, addedMember);

        // Оновлюємо чат. Якщо чату не існує, MatchedCount буде 0
        var result = await context.Chats.UpdateOneAsync(c => c.Id == chatId, update);

        if (result.MatchedCount == 0)
        {
            throw new NotFoundException($"Chat with id {chatId} not found");
        }

        return addedMember;
    }
    
    public async Task<ChatMember?> UpdateChatMemberAsync(Guid chatId, Guid memberId, ChatMember updatedMember)
    {
        // Шукаємо чат, у якому є цей учасник
        var filter = Builders<Chat>.Filter.And(
            Builders<Chat>.Filter.Eq(c => c.Id, chatId),
            Builders<Chat>.Filter.ElemMatch(c => c.Members, m => m.MemberId == memberId)
        );

        // Оператор $ (позиційний оператор) оновлює лише той елемент масиву, який знайшов ElemMatch.
        // Ми використовуємо рядок "Members.$.PermissionLevel" для прямої вказівки базі.
        var update = Builders<Chat>.Update
            .Set("Members.$.PermissionLevel", updatedMember.PermissionLevel);

        var options = new FindOneAndUpdateOptions<Chat>
        {
            ReturnDocument = ReturnDocument.After,
            Projection = Builders<Chat>.Projection.Include(c => c.Members) // Повертаємо тільки масив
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
}
