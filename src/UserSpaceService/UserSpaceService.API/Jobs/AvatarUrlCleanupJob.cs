using Microsoft.EntityFrameworkCore;
using UserSpaceService.ABS.IServices;
using UserSpaceService.DAL.Data;

namespace UserSpaceService.API.Jobs;

/// <summary>
/// Nulls out AvatarUrl fields on Users and Spaces whose referenced file is missing from disk.
/// Runs once at startup so stale URLs from manual file deletions or failed uploads don't cause
/// repeated 404s on the gateway.
/// </summary>
public sealed class AvatarUrlCleanupJob(
    IServiceProvider serviceProvider,
    ILogger<AvatarUrlCleanupJob> logger) : IHostedService
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        try
        {
            using var scope = serviceProvider.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<UserSpaceDbContext>();
            var avatarService = scope.ServiceProvider.GetRequiredService<IAvatarService>();

            var usersFixed = 0;
            var users = await db.Users
                .Where(u => u.AvatarUrl != null)
                .ToListAsync(cancellationToken);
            foreach (var user in users.Where(user => !avatarService.AvatarFileExists(user.AvatarUrl)))
            {
                user.AvatarUrl = null;
                usersFixed++;
            }

            var spacesFixed = 0;
            var spaces = await db.Spaces
                .Where(s => s.AvatarUrl != null)
                .ToListAsync(cancellationToken);
            foreach (var space in spaces.Where(space => !avatarService.AvatarFileExists(space.AvatarUrl)))
            {
                space.AvatarUrl = null;
                spacesFixed++;
            }

            if (usersFixed > 0 || spacesFixed > 0)
            {
                await db.SaveChangesAsync(cancellationToken);
                logger.LogInformation(
                    "Cleared stale avatar URLs: {Users} users, {Spaces} spaces",
                    usersFixed, spacesFixed);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to run AvatarUrlCleanupJob");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
