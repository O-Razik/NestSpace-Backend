using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserSpaceService.ABS.Dtos;
using UserSpaceService.ABS.Exceptions;
using UserSpaceService.ABS.IHelpers;
using UserSpaceService.ABS.IServices;
using UserSpaceService.BLL.Helpers;
using UserSpaceService.BLL.Mappers;

namespace UserSpaceService.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController(
    IUserService service,
    IAvatarService avatarService,
    IGetCurrentUser currentUser) : ControllerBase
{
    [Authorize]
    [HttpGet("{userId:guid}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetUser(Guid userId)
    {
        if (userId == Guid.Empty)
        {
            throw new BadRequestException("User ID cannot be empty.");
        }

        var user = await service.GetUserByIdAsync(userId);
        if (user == null)
        {
            throw new NotFoundException("User not found.");
        }

        return Ok(currentUser.UserId() == userId
            ? user.ToDto()
            : user.ToShortDto());
    }

    [Authorize]
    [HttpGet("search/by-email/{email}")]
    [ProducesResponseType(typeof(UserDtoShort), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDtoShort>> GetUserByEmailAsync(string email)
    {
        if (string.IsNullOrEmpty(email))
        {
            throw new BadRequestException("Email cannot be empty.");
        }

        var user = await service.GetUserByEmailAsync(email);
        if (user == null)
        {
            throw new NotFoundException("User not found.");
        }

        return Ok(user.ToShortDto());
    }
    
    [Authorize]
    [HttpGet("search/by-username/{username}")]
    [ProducesResponseType(typeof(UserDtoShort), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDtoShort>> GetUserByUsernameAsync(string username)
    {
        if (string.IsNullOrEmpty(username))
        {
            throw new BadRequestException("Username cannot be empty.");
        }

        var user = await service.GetUserByUsernameAsync(username);
        if (user == null)
        {
            throw new NotFoundException("User not found.");
        }

        return Ok(user.ToShortDto());
    }
    
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetMyself()
    {
        var userId = currentUser.UserId();
        var user = await service.GetUserByIdAsync(userId);
        if (user == null)
        {
            throw new NotFoundException("User not found.");
        }

        return Ok(user.ToDto());
    }

    [Authorize]
    [HttpPost("me/external-login/link")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> LinkExternalLoginAsync(
        [FromServices] ExternalTokenValidatorFactory factory,
        [FromBody] ExternalLoginDtoShort externalLoginDto)
    {
        var validator = factory.Create(externalLoginDto.Provider);
        var (providerUserId, _) = await validator.ValidateAsync(externalLoginDto.ProviderKey);

        if (providerUserId is null)
        {
            throw new UnauthorizedException("Invalid token.");
        }

        var userId = currentUser.UserId();
        var updatedUser = await service.AddExternalLoginAsync(userId, externalLoginDto.Provider, providerUserId);

        if (updatedUser == null)
        {
            throw new NotFoundException("User not found.");
        }

        return Ok(updatedUser.ToDto());
    }

    [Authorize]
    [HttpPost("{userId}/external-login/add")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> AddExternalLoginAsync(
        Guid userId,
        [FromBody] ExternalLoginDtoShort externalLoginDto)
    {
        var updatedUser = await service.AddExternalLoginAsync(
            userId,
            externalLoginDto.Provider,
            externalLoginDto.ProviderKey);

        if (updatedUser == null)
        {
            throw new NotFoundException("User not found or external login already exists.");
        }

        return Created(new Uri(string.Empty, UriKind.Relative), updatedUser.ToDto());
    }

    [Authorize]
    [HttpPut("{userId:guid}/update")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> UpdateAsync(
        [FromRoute] Guid userId,
        [FromForm] string username,
        [FromForm] string email,
        IFormFile? avatar)
    {
        if (userId == Guid.Empty)
        {
            throw new BadRequestException("User ID cannot be empty.");
        }

        if (userId != currentUser.UserId())
        {
            throw new ForbiddenException("You can only update your own account.");
        }

        var user = await service.GetUserByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        if (avatar != null)
        {
            var oldAvatarUrl = user.AvatarUrl;
            user.AvatarUrl = await avatarService.SaveAvatarAsync(
                avatar.OpenReadStream(), avatar.FileName, avatar.Length, "users", userId);
            await avatarService.DeleteAvatarAsync(oldAvatarUrl);
        }

        user.Username = username.Trim();
        user.Email = email.Trim();

        var updated = await service.UpdateUserAsync(user)
            ?? throw new NotFoundException("User not found.");

        return Ok(updated.ToDto());
    }

    [Authorize]
    [HttpDelete("me/avatar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteAvatarAsync()
    {
        var userId = currentUser.UserId();
        var user = await service.GetUserByIdAsync(userId)
            ?? throw new NotFoundException("User not found.");

        await avatarService.DeleteAvatarAsync(user.AvatarUrl);
        await service.UpdateUserAvatarAsync(userId, null);

        return NoContent();
    }

    [Authorize]
    [HttpPut("me/change-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> ChangePasswordAsync([FromBody] ChangePasswordDto dto)
    {
        var userId = currentUser.UserId();
        await service.ChangePasswordAsync(userId, dto.CurrentPassword, dto.NewPassword);
        return NoContent();
    }

    [Authorize]
    [HttpDelete("me/external-login/{loginId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> RemoveExternalLoginAsync(Guid loginId)
    {
        var userId = currentUser.UserId();
        var result = await service.RemoveExternalLoginAsync(userId, loginId);
        if (!result)
        {
            throw new NotFoundException("External login not found.");
        }

        return NoContent();
    }

    [Authorize]
    [HttpDelete("{userId:guid}/delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteAsync(Guid userId)
    {
        if (currentUser.UserId() != userId)
        {
            throw new ForbiddenException("You can only delete your own account.");
        }

        var result = await service.DeleteUserAsync(userId);
        if (!result)
        {
            throw new NotFoundException("User not found.");
        }

        return NoContent();
    }
}
