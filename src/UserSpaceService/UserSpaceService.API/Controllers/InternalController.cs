using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserSpaceService.ABS.IRepositories;

namespace UserSpaceService.API.Controllers;

/// <summary>
/// Service-to-service endpoints (e.g. cache bootstrap for ChatNotifyService).
/// Anonymous because it runs on the internal Docker network; protect with a
/// gateway/IP allowlist in production.
/// </summary>
[AllowAnonymous]
[Route("api/internal")]
[ApiController]
public class InternalController(ISpaceMemberRepository memberRepository) : ControllerBase
{
    /// <summary>Returns all memberships for a specific space (used by ChatNotify for lazy cache population).</summary>
    [HttpGet("spaces/{spaceId:guid}/members")]
    [ProducesResponseType(typeof(IEnumerable<Guid>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<Guid>>> GetSpaceMembers([FromRoute] Guid spaceId)
    {
        var members = await memberRepository.GetBySpaceAsync(spaceId);
        return Ok(members.Select(m => m.UserId));
    }
}
