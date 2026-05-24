using UserSpaceService.ABS.Filters;
using UserSpaceService.ABS.Models;

namespace UserSpaceService.ABS.IServices;

public interface IUserService
{
    Task<PagedResult<User>> SearchUsersAsync(UserFilter filter);

    Task<User?> GetUserByIdAsync(Guid userId);

    Task<User?> GetUserByUsernameAsync(string username);

    Task<User?> GetUserByEmailAsync(string email);

    Task<User?> UpdateUserAsync(User user);

    Task<User?> UpdateUserAvatarAsync(Guid userId, string? avatarUrl);

    Task<bool> DeleteUserAsync(Guid userId);

    Task ChangePasswordAsync(Guid userId, string currentPassword, string newPassword);

    Task<User?> AddExternalLoginAsync(Guid userId, Provider provider, string providerUserId);

    Task<bool> RemoveExternalLoginAsync(Guid userId, Guid loginId);
}
