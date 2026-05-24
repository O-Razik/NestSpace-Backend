using ChatNotifyService.ABS.IHelpers;
using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.Models;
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

        return message?.FirstOrDefault(r => r.ReaderId == readerId);
    }

    public async Task<bool> ExistsAsync(Guid messageId, Guid readerId)
    {
        return await context.Messages
            .Find(m => m.Id == messageId && m.ReadBy.Any(r => r.ReaderId == readerId))
            .AnyAsync();
    }

    public async Task<MessageRead> MarkAsReadAsync(Guid messageId, Guid readerId)
    {
        var readRecord = new MessageRead
        {
            ReaderId = readerId,
            ReadAt = dateTimeProvider.UtcNow.UtcDateTime
        };

        var filter = Builders<Message>.Filter.And(
            Builders<Message>.Filter.Eq(m => m.Id, messageId),
            Builders<Message>.Filter.Not(Builders<Message>.Filter.ElemMatch(m => m.ReadBy, r => r.ReaderId == readerId))
        );

        var update = Builders<Message>.Update.Push(m => m.ReadBy, readRecord);
        var result = await context.Messages.UpdateOneAsync(filter, update);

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
            ReadAt = dateTimeProvider.UtcNow.UtcDateTime
        };

        var filter = Builders<Message>.Filter.And(
            Builders<Message>.Filter.In(m => m.Id, messageIds),
            Builders<Message>.Filter.Not(Builders<Message>.Filter.ElemMatch(m => m.ReadBy, r => r.ReaderId == readerId))
        );

        var update = Builders<Message>.Update.Push(m => m.ReadBy, readRecord);

        await context.Messages.UpdateManyAsync(filter, update);

        return messageIds.Select(_ => readRecord).ToList();
    }
}
