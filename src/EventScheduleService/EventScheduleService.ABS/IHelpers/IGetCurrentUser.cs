namespace EventScheduleService.ABS.IHelpers;

public interface IGetCurrentUser
{
    Guid UserId();
    
    Task<Guid> EnsureModeratorAsync(Guid spaceId);
    
    bool IsAuthenticated { get; }
}
