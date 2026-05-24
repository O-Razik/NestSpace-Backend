using UserSpaceService.ABS.Filters;
using UserSpaceService.ABS.IRepositories;
using UserSpaceService.ABS.IServices;
using UserSpaceService.ABS.Models;
using UserSpaceService.BLL.Helpers;
using UserSpaceService.BLL.Localization;

namespace UserSpaceService.BLL.Services;

public class UserService(
    IUserRepository repository,
    PasswordService passwordService,
    ITokenService tokenService,
    ITranslator t)
    : IUserService
{
    public async Task<PagedResult<User>> SearchUsersAsync(UserFilter filter)
    {
        return await repository.SearchAsync(filter);
    }

    public async Task<User?> GetUserByIdAsync(Guid userId)
    {
        Guard.AgainstEmptyGuid(userId);
        return await repository.GetByIdAsync(userId);
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        Guard.AgainstNullOrEmpty(username);
        return await repository.GetByUsernameAsync(username);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        Guard.AgainstNullOrEmpty(email);
        return await repository.GetByEmailAsync(email);
    }

    public async Task<User?> UpdateUserAsync(User user)
    {
        Guard.AgainstNull(user);
        Guard.AgainstNullOrEmpty(user.Username);
        user.NormalizedUsername = user.Username.Trim().ToUpperInvariant();
        user.NormalizedEmail = user.Email.Trim().ToUpperInvariant();
        return await repository.UpdateAsync(user);
    }

    public async Task<User?> UpdateUserAvatarAsync(Guid userId, string? avatarUrl)
    {
        Guard.AgainstEmptyGuid(userId);
        var user = await repository.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException($"User with ID {userId} not found.");
        user.AvatarUrl = avatarUrl;
        return await repository.UpdateAsync(user);
    }

    public async Task<bool> DeleteUserAsync(Guid userId)
    {
        Guard.AgainstEmptyGuid(userId);
        await tokenService.RevokeAllUserTokensAsync(userId);
        return await repository.DeleteAsync(userId);
    }

    public async Task ChangePasswordAsync(Guid userId, string currentPassword, string newPassword)
    {
        Guard.AgainstEmptyGuid(userId);
        Guard.AgainstNullOrEmpty(currentPassword);
        Guard.AgainstNullOrEmpty(newPassword);

        var user = await repository.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException($"User with ID {userId} not found.");

        if (!passwordService.VerifyPassword(currentPassword, user.PasswordHash))
        {
            throw new UnauthorizedAccessException(t.Get("auth.currentPasswordIncorrect"));
        }

        user.PasswordHash = passwordService.HashPassword(newPassword);
        await repository.UpdateAsync(user);
    }

    public async Task<User?> AddExternalLoginAsync(Guid userId, Provider provider, string providerUserId)
    {
        Guard.AgainstEmptyGuid(userId);
        Guard.AgainstNullOrEmpty(providerUserId);

        var user = await repository.GetByIdAsync(userId);
        if (user == null)
        {
            throw new InvalidOperationException(t.Get("auth.userNotFound"));
        }

        if (user.ExternalLogins.Any(el => el.Provider == provider && el.ProviderKey == providerUserId))
        {
            return user;
        }

        await repository.AddExternalLoginAsync(user, provider, providerUserId);

        return user;
    }

    public async Task<bool> RemoveExternalLoginAsync(Guid userId, Guid loginId)
    {
        Guard.AgainstEmptyGuid(userId);
        Guard.AgainstEmptyGuid(loginId);
        return await repository.RemoveExternalLoginAsync(userId, loginId);
    }
}
