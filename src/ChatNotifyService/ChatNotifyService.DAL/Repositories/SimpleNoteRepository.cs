using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.DAL.Data;
using MongoDB.Driver;

namespace ChatNotifyService.DAL.Repositories;

public class SimpleNoteRepository(ChatNotifyDbContext context) : ISimpleNoteRepository
{
    public async Task<IEnumerable<SimpleNote>> GetAllAsync(Guid spaceId, bool includeArchived, int page, int pageSize)
    {
        var filter = includeArchived
            ? Builders<SimpleNote>.Filter.Eq(n => n.SpaceId, spaceId)
            : Builders<SimpleNote>.Filter.And(
                Builders<SimpleNote>.Filter.Eq(n => n.SpaceId, spaceId),
                Builders<SimpleNote>.Filter.Eq(n => n.IsArchived, false));

        return await context.Notes
            .Find(filter)
            .SortByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }

    public async Task<SimpleNote?> GetByIdAsync(Guid noteId)
    {
        return await context.Notes.Find(n => n.Id == noteId).FirstOrDefaultAsync();
    }

    public async Task<SimpleNote> CreateAsync(SimpleNote simpleNote)
    {
        await context.Notes.InsertOneAsync(simpleNote);
        return simpleNote;
    }

    public async Task<SimpleNote?> UpdateAsync(SimpleNote simpleNote)
    {
        var result = await context.Notes.ReplaceOneAsync(n => n.Id == simpleNote.Id, simpleNote);
        return result.ModifiedCount > 0 ? simpleNote : null;
    }

    public async Task<bool> DeleteAsync(Guid noteId)
    {
        var result = await context.Notes.DeleteOneAsync(n => n.Id == noteId);
        return result.DeletedCount > 0;
    }

    public async Task<bool> DeleteBySpaceIdAsync(Guid spaceId)
    {
        var result = await context.Notes.DeleteManyAsync(n => n.SpaceId == spaceId);
        return result.DeletedCount > 0;
    }

    public async Task<IEnumerable<SimpleNote>> GetByCategoryAsync(Guid spaceId, Guid categoryId, bool includeArchived, int page, int pageSize)
    {
        var filter = includeArchived
            ? Builders<SimpleNote>.Filter.And(
                Builders<SimpleNote>.Filter.Eq(n => n.SpaceId, spaceId),
                Builders<SimpleNote>.Filter.Eq(n => n.CategoryId, categoryId))
            : Builders<SimpleNote>.Filter.And(
                Builders<SimpleNote>.Filter.Eq(n => n.SpaceId, spaceId),
                Builders<SimpleNote>.Filter.Eq(n => n.CategoryId, categoryId),
                Builders<SimpleNote>.Filter.Eq(n => n.IsArchived, false));

        return await context.Notes
            .Find(filter)
            .SortByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }

    public async Task<IEnumerable<SimpleNote>> GetBySubgroupAsync(Guid spaceId, Guid subgroupId, bool includeArchived, int page, int pageSize)
    {
        var filter = includeArchived
            ? Builders<SimpleNote>.Filter.And(
                Builders<SimpleNote>.Filter.Eq(n => n.SpaceId, spaceId),
                Builders<SimpleNote>.Filter.Eq(n => n.SubgroupId, subgroupId))
            : Builders<SimpleNote>.Filter.And(
                Builders<SimpleNote>.Filter.Eq(n => n.SpaceId, spaceId),
                Builders<SimpleNote>.Filter.Eq(n => n.SubgroupId, subgroupId),
                Builders<SimpleNote>.Filter.Eq(n => n.IsArchived, false));

        return await context.Notes
            .Find(filter)
            .SortByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }
}
