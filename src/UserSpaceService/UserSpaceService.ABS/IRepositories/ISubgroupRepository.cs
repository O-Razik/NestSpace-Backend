using UserSpaceService.ABS.Models;

namespace UserSpaceService.ABS.IRepositories;

public interface ISubgroupRepository
{
    Task<IEnumerable<Subgroup>> GetBySpaceAsync(Guid spaceId);

    Task<Subgroup?> GetByIdAsync(Guid subgroupId);

    Task<Subgroup> CreateAsync(Guid spaceId, string name);

    Task<bool> DeleteAsync(Guid subgroupId);
}
