using UserSpaceService.ABS.Dtos;
using UserSpaceService.ABS.IRepositories;
using UserSpaceService.ABS.IServices;
using UserSpaceService.ABS.Models;
using UserSpaceService.BLL.Helpers;
using UserSpaceService.BLL.Localization;

namespace UserSpaceService.BLL.Services;

public class AuthService(
    IUserRepository repository,
    PasswordService passwordService,
    ITokenService tokenService,
    ITranslator t)
    : IAuthService
{
    private const int AccessTokenExpirySeconds = 7200;

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
    {
        var passwordHash = passwordService.HashPassword(registerDto.Password);
        var user = await repository.CreateAsync(registerDto.Username, registerDto.Email, passwordHash);
        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> RegisterByExternalProviderAsync(Provider provider, string providerUserId, string email)
    {
        Guard.AgainstNullOrEmpty(providerUserId);
        Guard.AgainstNullOrEmpty(email);

        var existing = await repository.GetByEmailAsync(email.Trim());
        if (existing != null)
        {
            await repository.AddExternalLoginAsync(existing, provider, providerUserId);
            return await GenerateAuthResponseAsync(existing);
        }

        var baseUsername = GetUsernameFromEmail(email);
        var uniqueUsername = await EnsureUniqueUsernameAsync(baseUsername);
        var user = await repository.CreateAsync(uniqueUsername, email, provider, providerUserId);

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
    {
        var user = await repository.GetByEmailAsync(loginDto.Email);
        if (user == null)
        {
            throw new UnauthorizedAccessException(t.Get("auth.invalidCredentials"));
        }

        if (!passwordService.VerifyPassword(loginDto.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException(t.Get("auth.invalidCredentials"));
        }

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto?> LoginByExternalProviderAsync(Provider provider, string providerUserId)
    {
        Guard.AgainstNullOrEmpty(providerUserId);
        var user = await repository.GetByExternalLoginAsync(provider, providerUserId);
        return user == null ? null : await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(string refreshToken)
    {
        Guard.AgainstNullOrEmpty(refreshToken);

        var token = await tokenService.GetRefreshTokenAsync(refreshToken);
        Guard.AgainstNull(token);

        if (!string.IsNullOrEmpty(token.ReplacedByToken))
        {
            throw new UnauthorizedAccessException(t.Get("auth.tokenReplaced"));
        }
        if (!tokenService.IsRefreshTokenValid(token))
        {
            throw new UnauthorizedAccessException(t.Get("auth.tokenInvalid"));
        }

        var newRefreshTokenValue = tokenService.GenerateRefreshToken();

        await tokenService.RevokeRefreshTokenAsync(refreshToken, newRefreshTokenValue);
        await tokenService.SaveRefreshTokenAsync(token.UserId, newRefreshTokenValue);

        var accessToken = tokenService.GenerateAccessToken(token.User);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshTokenValue,
            TokenType = "Bearer",
            ExpiresIn = AccessTokenExpirySeconds,
            User = new UserDtoShort
            {
                Id = token.User.Id,
                Username = token.User.Username,
                Email = token.User.Email,
            },
        };
    }

    public async Task LogoutAsync(string refreshToken)
    {
        Guard.AgainstNullOrEmpty(refreshToken);
        await tokenService.RevokeRefreshTokenAsync(refreshToken, null);
    }

    private async Task<AuthResponseDto> GenerateAuthResponseAsync(User user)
    {
        Guard.AgainstNull(user);
        var accessToken = tokenService.GenerateAccessToken(user);
        var refreshToken = tokenService.GenerateRefreshToken();
        await tokenService.SaveRefreshTokenAsync(user.Id, refreshToken);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            TokenType = "Bearer",
            ExpiresIn = AccessTokenExpirySeconds,
            User = new UserDtoShort
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
            },
        };
    }

    private static string GetUsernameFromEmail(string email)
    {
        Guard.AgainstNullOrEmpty(email);
        var atIndex = email.IndexOf('@');
        return atIndex <= 0 ? email : email[..atIndex];
    }

    private async Task<string> EnsureUniqueUsernameAsync(string baseUsername)
    {
        Guard.AgainstNullOrEmpty(baseUsername);
        var username = baseUsername;
        while (await repository.GetByUsernameAsync(username) != null)
        {
            var counter = Random.Shared.Next(1, 1000);
            username = $"{baseUsername}{counter}";
        }
        return username;
    }
}
