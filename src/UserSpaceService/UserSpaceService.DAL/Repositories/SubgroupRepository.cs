using Microsoft.EntityFrameworkCore;
using UserSpaceService.ABS.IRepositories;
using UserSpaceService.ABS.Models;
using UserSpaceService.DAL.Data;

namespace UserSpaceService.DAL.Repositories;

public class SubgroupRepository(UserSpaceDbContext context) : ISubgroupRepository
{
    public async Task<IEnumerable<Subgroup>> GetBySpaceAsync(Guid spaceId)
    {
        return await context.Subgroups
            .Where(sg => sg.SpaceId == spaceId)
            .ToListAsync();
    }

    public async Task<Subgroup?> GetByIdAsync(Guid subgroupId)
    {
        return await context.Subgroups.FindAsync(subgroupId);
    }

    public async Task<Subgroup> CreateAsync(Guid spaceId, string name)
    {
        var subgroup = new Subgroup
        {
            Id = Guid.NewGuid(),
            SpaceId = spaceId,
            Name = name,
        };
        context.Subgroups.Add(subgroup);
        await context.SaveChangesAsync();
        return subgroup;
    }

    public async Task<bool> DeleteAsync(Guid subgroupId)
    {
        var subgroup = await context.Subgroups.FindAsync(subgroupId);
        if (subgroup == null) return false;
        context.Subgroups.Remove(subgroup);
        await context.SaveChangesAsync();
        return true;
    }
}
