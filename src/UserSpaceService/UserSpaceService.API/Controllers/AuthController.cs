using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserSpaceService.ABS.Dtos;
using UserSpaceService.ABS.Exceptions;
using UserSpaceService.ABS.IServices;
using UserSpaceService.BLL.Helpers;

namespace UserSpaceService.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController(IAuthService authService) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponseDto>> RegisterAsync(
        [FromBody] RegisterDto registerDto)
    { 
        var authResponse = await authService.RegisterAsync(registerDto);
        return Created(
            new Uri($"/users/{authResponse.User.Id}", UriKind.Relative),
            authResponse);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponseDto>> LoginAsync([FromBody] LoginDto loginDto)
    {
        var authResponse = await authService.LoginAsync(loginDto);
        return Ok(authResponse);
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponseDto>> RefreshTokenAsync([FromBody] RefreshTokenRequestDto request)
    {
        var authResponse = await authService.RefreshTokenAsync(request.RefreshToken);
        return Ok(authResponse);
    }

    [Authorize]
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> LogoutAsync([FromBody] RefreshTokenRequestDto request)
    {
        await authService.LogoutAsync(request.RefreshToken);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("register/external")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponseDto>> RegisterByExternalProviderAsync(
        [FromServices] ExternalTokenValidatorFactory factory,
        [FromBody] ExternalLoginDtoShort externalLoginDto)
    {
        var validator = factory.Create(externalLoginDto.Provider);
        var (providerUserId, email) = await validator.ValidateAsync(externalLoginDto.ProviderKey);

        if (providerUserId is null || email is null)
        {
            throw new UnauthorizedException("Invalid token.");
        }
        
        var authResponse = await authService.RegisterByExternalProviderAsync(
            externalLoginDto.Provider,
            providerUserId,
            email);

        return Created(
            new Uri($"/users/{authResponse.User.Id}", UriKind.Relative),
            authResponse);
    }

    [AllowAnonymous]
    [HttpPost("login/external")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponseDto>> LoginByExternalProviderAsync(
        [FromServices] ExternalTokenValidatorFactory factory,
        [FromBody] ExternalLoginDtoShort externalLoginDto)
    {
        var validator = factory.Create(externalLoginDto.Provider);
        var (providerUserId, _) = await validator.ValidateAsync(externalLoginDto.ProviderKey);

        if (providerUserId is null)
        {
            throw new UnauthorizedException("Invalid token.");
        }
        
        var authResponse = await authService.LoginByExternalProviderAsync(
            externalLoginDto.Provider,
            providerUserId);

        return Ok(authResponse);
    }
}
