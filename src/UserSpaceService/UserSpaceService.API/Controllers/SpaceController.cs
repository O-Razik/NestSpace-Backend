using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserSpaceService.ABS.Dtos;
using UserSpaceService.ABS.Exceptions;
using UserSpaceService.ABS.IHelpers;
using UserSpaceService.ABS.IServices;
using UserSpaceService.BLL.Helpers;
using UserSpaceService.BLL.Mappers;
using UserSpaceService.ABS.Models;

namespace UserSpaceService.API.Controllers;

[Authorize]
[Route("api/[controller]")]
[ApiController]
public class SpaceController(
    ISpaceService spaceService,
    IAvatarService avatarService,
    IGetCurrentUser currentUser)
    : ControllerBase
{

    [HttpGet("my-spaces")]
    [ProducesResponseType(typeof(IEnumerable<SpaceDtoShort>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IEnumerable<SpaceDtoShort>>> GetAllSpacesOfUserAsync()
    {
        var userId = currentUser.UserId();
        var result = await spaceService.GetAllSpacesOfUserAsync(userId);
        return Ok(result.Select(x => x.ToShortDto()));
    }

    [HttpGet("{spaceId:guid}")]
    [ProducesResponseType(typeof(SpaceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SpaceDto>> GetSpaceByIdAsync([FromRoute] Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var result = await spaceService.GetSpaceByIdAsync(spaceId);
        
        if (result == null)
        {
            throw new NotFoundException("Space not found.");
        }
        
        return Ok(result.ToDto());
    }

    [HttpGet("{spaceId:guid}/members")]
    [ProducesResponseType(typeof(IEnumerable<SpaceMemberDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<SpaceMemberDto>>> GetSpaceMembersAsync(
        [FromRoute] Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var members = await spaceService.GetSpaceMembersAsync(spaceId);
        return Ok(members.Select(m => m.ToDto()));
    }

    [HttpPost("create")]
    [ProducesResponseType(typeof(SpaceDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<SpaceDto>> CreateSpaceAsync([FromBody] CreateSpaceDto createSpaceDto)
    {
        var currentUserId = currentUser.UserId();
        
        if (createSpaceDto.CreatorId != currentUserId)
        {
            throw new ForbiddenException("You can only create spaces for yourself.");
        }
        
        var result = await spaceService.CreateSpaceAsync(createSpaceDto);
        return Created(new Uri($"spaces/{result.Id}", UriKind.Relative), result.ToDto());
    }

    [HttpPut("{spaceId:guid}/update")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(typeof(SpaceDtoShort), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SpaceDtoShort>> UpdateSpaceAsync(
        [FromRoute] Guid spaceId,
        [FromForm] string name,
        IFormFile? avatar)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var currentUserId = currentUser.UserId();

        if (string.IsNullOrWhiteSpace(name))
            throw new BadRequestException("Space name cannot be null or empty.");

        var space = await spaceService.GetSpaceByIdAsync(spaceId)
            ?? throw new NotFoundException("Space not found.");

        string? newAvatarUrl = null;
        if (avatar != null)
        {
            var oldAvatarUrl = space.AvatarUrl;
            newAvatarUrl = await avatarService.SaveAvatarAsync(
                avatar.OpenReadStream(), avatar.FileName, avatar.Length, "spaces", spaceId);
            await avatarService.DeleteAvatarAsync(oldAvatarUrl);
        }

        var result = await spaceService.UpdateSpaceAsync(spaceId, name, newAvatarUrl, currentUserId)
            ?? throw new NotFoundException("Space not found.");

        return Ok(result.ToShortDto());
    }

    [HttpDelete("{spaceId:guid}/delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteSpaceAsync(Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var result = await spaceService.DeleteSpaceAsync(spaceId);
        
        if (!result)
        {
            throw new NotFoundException("Space not found.");
        }
        
        return NoContent();
    }

    [HttpDelete("{spaceId:guid}/avatar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteSpaceAvatarAsync([FromRoute] Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var currentUserId = currentUser.UserId();

        var space = await spaceService.GetSpaceByIdAsync(spaceId)
            ?? throw new NotFoundException("Space not found.");

        await avatarService.DeleteAvatarAsync(space.AvatarUrl);
        await spaceService.UpdateSpaceAvatarAsync(spaceId, null, currentUserId);

        return NoContent();
    }

    [HttpPost("{spaceId:guid}/role/create")]
    [ProducesResponseType(typeof(SpaceRoleDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<SpaceRoleDto>> CreateSpaceRoleAsync(
        [FromRoute] Guid spaceId, 
        [FromBody] SpaceRoleDtoShort role)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var currentUserId = currentUser.UserId();
        
        var result = await spaceService.CreateSpaceRoleAsync(
            spaceId,
            role.Name,
            (Permission)role.RolePermissions,
            currentUserId);
        
        return Created(new Uri($"spaces/{spaceId}/role/{result.Id}", UriKind.Relative), result.ToDto());
    }

    [HttpPut("{spaceId:guid}/role/update")]
    [ProducesResponseType(typeof(SpaceRoleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<SpaceRoleDto>> UpdateSpaceRoleAsync([FromBody] SpaceRoleDto spaceRole)
    {
        var currentUserId = currentUser.UserId();
        
        var result = await spaceService.UpdateSpaceRoleAsync(
            spaceRole.ToEntity(), 
            currentUserId);
        
        if (result == null)
        {
            throw new NotFoundException("Space role not found.");
        }
        
        return Ok(result.ToDto());
    }

    [HttpDelete("{spaceId:guid}/role/{roleId:guid}/delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult> DeleteSpaceRoleAsync(
        [FromRoute] Guid spaceId, 
        [FromRoute] Guid roleId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(roleId);
        var currentUserId = currentUser.UserId();
        
        var result = await spaceService.DeleteSpaceRoleAsync(spaceId, roleId, currentUserId);
        
        if (!result)
        {
            throw new NotFoundException("Space role not found.");
        }
        
        return NoContent();
    }

    [HttpPost("{spaceId:guid}/owner/transfer/{newOwnerId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> TransferOwnershipAsync(
        [FromRoute] Guid spaceId,
        [FromRoute] Guid newOwnerId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(newOwnerId);
        var currentUserId = currentUser.UserId();

        await spaceService.TransferOwnershipAsync(spaceId, currentUserId, newOwnerId);
        return NoContent();
    }

    [HttpPost("{spaceId:guid}/member/add")]
    [ProducesResponseType(typeof(SpaceMemberDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<SpaceMemberDto>> AddMemberToSpaceAsync(
        [FromRoute] Guid spaceId, 
        [FromBody] AddSpaceMemberDto member)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var result = await spaceService.AddMemberToSpaceAsync(spaceId, member.UserId, member.RoleId);
        return Created(new Uri($"space/{spaceId}/member/{result.UserId}", UriKind.Relative), result.ToDto());
    }

    [HttpPut("{spaceId:guid}/member/update")]
    [ProducesResponseType(typeof(SpaceMemberDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SpaceMemberDto>> UpdateSpaceMemberAsync([FromBody] SpaceMemberDtoShort spaceMember)
    {
        var result = await spaceService.UpdateSpaceMemberAsync(spaceMember.ToEntity());
        
        if (result == null)
        {
            throw new NotFoundException("Space member not found.");
        }
        
        return Ok(result.ToDto());
    }

    [HttpDelete("{spaceId:guid}/member/remove/{userId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> RemoveMemberFromSpaceAsync(
        [FromRoute] Guid spaceId, [FromRoute] Guid userId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(userId);
        var result = await spaceService.RemoveMemberFromSpaceAsync(spaceId, userId);

        if (!result)
        {
            throw new NotFoundException("Space member not found.");
        }

        return NoContent();
    }

    [HttpGet("{spaceId:guid}/subgroups")]
    [ProducesResponseType(typeof(IEnumerable<SubgroupDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IEnumerable<SubgroupDto>>> GetSubgroupsAsync([FromRoute] Guid spaceId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var result = await spaceService.GetSubgroupsBySpaceAsync(spaceId);
        return Ok(result.Select(sg => sg.ToDto()));
    }

    [HttpPost("{spaceId:guid}/subgroup/create")]
    [ProducesResponseType(typeof(SubgroupDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SubgroupDto>> CreateSubgroupAsync(
        [FromRoute] Guid spaceId,
        [FromBody] CreateSubgroupDto dto)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var currentUserId = currentUser.UserId();
        var result = await spaceService.CreateSubgroupAsync(spaceId, dto.Name, currentUserId);
        return Created(new Uri($"spaces/{spaceId}/subgroup/{result.Id}", UriKind.Relative), result.ToDto());
    }

    [HttpDelete("{spaceId:guid}/subgroup/{subgroupId:guid}/delete")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> DeleteSubgroupAsync(
        [FromRoute] Guid spaceId,
        [FromRoute] Guid subgroupId)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(subgroupId);
        var currentUserId = currentUser.UserId();
        var result = await spaceService.DeleteSubgroupAsync(spaceId, subgroupId, currentUserId);

        if (!result)
        {
            throw new NotFoundException("Subgroup not found.");
        }

        return NoContent();
    }
}
