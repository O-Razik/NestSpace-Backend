namespace EventScheduleService.ABS.IHelpers;

public interface IGetCurrentUser
{
    Guid UserId();
    
    Task<Guid> EnsureModerator(Guid spaceId);
    
    bool IsAuthenticated { get; }
}
