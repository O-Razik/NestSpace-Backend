using UserSpaceService.ABS.Dtos;
using UserSpaceService.ABS.Models;

namespace UserSpaceService.ABS.IServices;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);

    Task<AuthResponseDto> RegisterByExternalProviderAsync(Provider provider, string providerUserId, string email);

    Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);

    Task<AuthResponseDto?> LoginByExternalProviderAsync(Provider provider, string providerUserId);

    Task<AuthResponseDto> RefreshTokenAsync(string refreshToken);

    Task LogoutAsync(string refreshToken);
}
