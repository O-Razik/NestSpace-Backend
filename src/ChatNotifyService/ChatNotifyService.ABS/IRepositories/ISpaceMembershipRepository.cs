namespace ChatNotifyService.ABS.IRepositories;

public interface ISpaceMembershipRepository
{
    Task<IReadOnlyList<Guid>> GetUserIdsBySpaceAsync(Guid spaceId);

    Task UpsertAsync(Guid spaceId, Guid userId, DateTime joinedAt);

    Task DeleteAsync(Guid spaceId, Guid userId);

    Task DeleteBySpaceAsync(Guid spaceId);

}
