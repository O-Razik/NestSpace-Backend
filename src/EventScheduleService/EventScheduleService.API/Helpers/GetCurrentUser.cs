using System.Security.Claims;
using EventScheduleService.ABS.Exceptions;
using EventScheduleService.ABS.IHelpers;
using EventScheduleService.ABS.IServices;

namespace EventScheduleService.API.Helpers;

public class GetCurrentUser(
    IHttpContextAccessor httpContextAccessor,
    IEventModeratorService eventModeratorService) : IGetCurrentUser{
    private ClaimsPrincipal User =>
        httpContextAccessor.HttpContext?.User ?? throw new UnauthorizedException("No user context available.");

    public Guid UserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
        {
            throw new UnauthorizedException("User ID claim not found in JWT token.");
        }

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedException("Invalid user ID format in JWT token.");
        }

        return userId;
    }

    public async Task<Guid> EnsureModeratorAsync(Guid spaceId)
    {
        var userId = UserId();

        var moderator = await eventModeratorService.ExistsAsync(spaceId, userId);

        if (moderator is null)
        {
            throw new ForbiddenException("User is not moderator.");
        }
        
        return userId;
    }

    public bool IsAuthenticated => User.Identity?.IsAuthenticated ?? false;
}
