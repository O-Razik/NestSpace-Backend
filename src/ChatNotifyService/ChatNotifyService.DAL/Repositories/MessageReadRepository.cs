using ChatNotifyService.ABS.IHelpers;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.Models; // Або ваш новий простір імен
using ChatNotifyService.DAL.Data;
using MongoDB.Driver;

namespace ChatNotifyService.DAL.Repositories;

public class MessageReadRepository(
    ChatNotifyDbContext context,
    IDateTimeProvider dateTimeProvider)
    : IMessageReadRepository
{
    public async Task<IEnumerable<MessageRead>> GetAllAsync(Guid messageId)
    {
        // Просто дістаємо масив ReadBy з конкретного повідомлення
        var message = await context.Messages
            .Find(m => m.Id == messageId)
            .Project(m => m.ReadBy)
            .FirstOrDefaultAsync();

        return message ?? new List<MessageRead>();
    }

    public async Task<MessageRead?> GetByIdAsync(Guid messageId, Guid readerId)
    {
        var message = await context.Messages
            .Find(m => m.Id == messageId)
            .Project(m => m.ReadBy)
            .FirstOrDefaultAsync();

        // Зверніть увагу: я використовую UserId замість ReaderId, як ми визначили в моделі
        return message?.FirstOrDefault(r => r.ReaderId == readerId);
    }

    public async Task<bool> ExistsAsync(Guid messageId, Guid readerId)
    {
        // Шукаємо повідомлення з таким Id, де в масиві ReadBy Є цей користувач
        return await context.Messages
            .Find(m => m.Id == messageId && m.ReadBy.Any(r => r.ReaderId == readerId))
            .AnyAsync();
    }

    public async Task<MessageRead> MarkAsReadAsync(Guid messageId, Guid readerId)
    {
        var readRecord = new MessageRead
        {
            ReaderId = readerId,
            ReadAt = dateTimeProvider.UtcNow.DateTime
        };

        // Хитрий фільтр: знаходимо повідомлення за Id, АЛЕ ТІЛЬКИ ЯКЩО користувача ще немає в масиві ReadBy
        var filter = Builders<Message>.Filter.And(
            Builders<Message>.Filter.Eq(m => m.Id, messageId),
            Builders<Message>.Filter.Not(Builders<Message>.Filter.ElemMatch(m => m.ReadBy, r => r.ReaderId == readerId))
        );

        // Якщо фільтр знайде документ, додаємо запис у масив
        var update = Builders<Message>.Update.Push(m => m.ReadBy, readRecord);
        var result = await context.Messages.UpdateOneAsync(filter, update);

        // Якщо ModifiedCount == 0, значить користувач вже прочитав повідомлення 
        // (фільтр не пройшов), тому повертаємо існуючий запис
        if (result.ModifiedCount == 0)
        {
            return await GetByIdAsync(messageId, readerId) ?? readRecord;
        }

        return readRecord;
    }

    public async Task<IEnumerable<MessageRead>> MarkAsReadsAsync(IEnumerable<Message> messages, Guid readerId)
    {
        var messageIds = messages.Select(m => m.Id).ToList();
        
        if (messageIds.Count == 0)
        {
            return new List<MessageRead>();
        }

        var readRecord = new MessageRead
        {
            ReaderId = readerId,
            ReadAt = dateTimeProvider.UtcNow.DateTime
        };

        // Замість циклу foreach робимо ОДИН запит до бази!
        // Фільтр: беремо всі повідомлення з переданого списку, де користувач ЩЕ НЕ в масиві ReadBy
        var filter = Builders<Message>.Filter.And(
            Builders<Message>.Filter.In(m => m.Id, messageIds),
            Builders<Message>.Filter.Not(Builders<Message>.Filter.ElemMatch(m => m.ReadBy, r => r.ReaderId == readerId))
        );

        var update = Builders<Message>.Update.Push(m => m.ReadBy, readRecord);

        // UpdateManyAsync миттєво оновить усі ці повідомлення
        await context.Messages.UpdateManyAsync(filter, update);

        // Для сумісності з вашим старим кодом повертаємо список доданих об'єктів
        // (у реальності часто повертають просто кількість оновлених документів)
        return messageIds.Select(id => readRecord).ToList();
    }
}