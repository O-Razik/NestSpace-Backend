using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.DAL.Data;
using MongoDB.Driver;

namespace ChatNotifyService.DAL.Repositories;

public class SpaceMembershipRepository(ChatNotifyDbContext context) : ISpaceMembershipRepository
{
    public async Task<IReadOnlyList<Guid>> GetUserIdsBySpaceAsync(Guid spaceId)
    {
        return await context.SpaceMemberships
            .Find(m => m.SpaceId == spaceId)
            .Project(m => m.UserId)
            .ToListAsync();
    }

    public async Task UpsertAsync(Guid spaceId, Guid userId, DateTime joinedAt)
    {
        var filter = Builders<SpaceMembership>.Filter.Where(m => m.SpaceId == spaceId && m.UserId == userId);
        var update = Builders<SpaceMembership>.Update
            .SetOnInsert(m => m.Id, Guid.NewGuid())
            .SetOnInsert(m => m.SpaceId, spaceId)
            .SetOnInsert(m => m.UserId, userId)
            .Set(m => m.JoinedAt, joinedAt);

        await context.SpaceMemberships.UpdateOneAsync(filter, update, new UpdateOptions { IsUpsert = true });
    }

    public async Task DeleteAsync(Guid spaceId, Guid userId)
    {
        await context.SpaceMemberships.DeleteOneAsync(m => m.SpaceId == spaceId && m.UserId == userId);
    }

    public async Task DeleteBySpaceAsync(Guid spaceId)
    {
        await context.SpaceMemberships.DeleteManyAsync(m => m.SpaceId == spaceId);
    }

}
