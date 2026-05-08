using ChatNotifyService.ABS.IHelpers;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.Models; // Або ваш оновлений простір імен
using ChatNotifyService.DAL.Data;
using MongoDB.Driver;

namespace ChatNotifyService.DAL.Repositories;

public class MessageRepository(
    ChatNotifyDbContext dbContext,
    IDateTimeProvider dateTimeProvider) : IMessageRepository
{
    public async Task<IEnumerable<Message>> GetAllAsync(Guid chatId, int pageNumber, int pageSize)
    {
        return await dbContext.Messages
            .Find(m => m.ChatId == chatId)
            .SortBy(m => m.CreatedAt) // Використовуємо CreatedAt з нашої моделі
            .Skip((pageNumber - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }

    public async Task<IEnumerable<Message>> GetRecentMessagesAsync(Guid chatId, int count = 20)
    {
        return await dbContext.Messages
            .Find(m => m.ChatId == chatId)
            .SortByDescending(m => m.CreatedAt)
            .Limit(count)
            .ToListAsync();
    }

    public async Task<IEnumerable<Message>> GetUnreadMessagesAsync(Guid chatId, Guid userId)
    {
        // Шукаємо повідомлення в чаті, де в масиві ReadBy НЕМАЄ об'єкта з поточним UserId
        return await dbContext.Messages
            .Find(m => m.ChatId == chatId && m.ReadBy.All(r => r.ReaderId != userId))
            .ToListAsync();
    }

    public async Task<Message?> GetByIdAsync(Guid messageId)
    {
        // Include() більше не потрібен. Масив ReadBy завантажується автоматично як частина документа.
        return await dbContext.Messages
            .Find(m => m.Id == messageId)
            .FirstOrDefaultAsync();
    }

    public async Task<Message> CreateAsync(Message message)
    {
        // Миттєва вставка, SaveChanges не потрібен
        await dbContext.Messages.InsertOneAsync(message);
        return message;
    }

    public async Task<Message?> UpdateAsync(Message updatedMessage)
    {
        // Формуємо набір змін, оновлюючи тільки ті поля, які дійсно змінилися
        var updateDefinition = Builders<Message>.Update
            .Set(m => m.Content, updatedMessage.Content)
            .Set(m => m.ModifiedAt, dateTimeProvider.UtcNow.DateTime)
            .Set(m => m.IsEdited, true)
            .Set(m => m.ReplyToMessageId, updatedMessage.ReplyToMessageId)
            .Set(m => m.IsDeleted, updatedMessage.IsDeleted);

        var options = new FindOneAndUpdateOptions<Message>
        {
            // Повертаємо оновлений документ, а не його стару версію
            ReturnDocument = ReturnDocument.After 
        };

        // Атомарне оновлення в базі даних
        return await dbContext.Messages.FindOneAndUpdateAsync(
            m => m.Id == updatedMessage.Id, 
            updateDefinition, 
            options);
    }

    public async Task<bool> DeleteAsync(Guid messageId)
    {
        var result = await dbContext.Messages.DeleteOneAsync(m => m.Id == messageId);
        
        return result.DeletedCount > 0;
    }
}
