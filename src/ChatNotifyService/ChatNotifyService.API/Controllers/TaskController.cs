using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.API.Helpers;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatNotifyService.API.Controllers;

[Authorize]
[Route("api/space/{spaceId:guid}/tasks")]
[ApiController]
public class TaskController(
    ITaskService taskService,
    GetUserHelper getUserHelper) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetAll(
        [FromRoute] Guid spaceId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var tasks = await taskService.GetAllTasksAsync(spaceId, page, pageSize);
        return Ok(tasks.Select(t => t.ToDto()));
    }

    [HttpGet("{taskId:guid}")]
    public async Task<ActionResult<TaskDto>> GetById([FromRoute] Guid taskId)
    {
        var task = await taskService.GetTaskByIdAsync(taskId);
        return task is null ? NotFound() : Ok(task.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create(
        [FromRoute] Guid spaceId,
        [FromBody] TaskCreateDto dto)
    {
        dto.SpaceId = spaceId;
        var memberId = getUserHelper.GetCurrentUserId();
        var created = await taskService.CreateTaskAsync(dto, memberId);
        return Created(new Uri($"api/space/{spaceId}/tasks/{created.Id}", UriKind.Relative), created.ToDto());
    }

    [HttpPut("{taskId:guid}")]
    public async Task<ActionResult<TaskDto>> Update(
        [FromRoute] Guid taskId,
        [FromBody] TaskUpdateDto dto)
    {
        var memberId = getUserHelper.GetCurrentUserId();
        var updated = await taskService.UpdateTaskAsync(taskId, dto, memberId);
        return updated is null ? NotFound() : Ok(updated.ToDto());
    }

    [HttpDelete("{taskId:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid taskId)
    {
        var memberId = getUserHelper.GetCurrentUserId();
        var deleted = await taskService.DeleteTaskAsync(taskId, memberId);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("category/{categoryId:guid}")]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetByCategory(
        [FromRoute] Guid spaceId,
        [FromRoute] Guid categoryId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var tasks = await taskService.GetTasksByCategoryAsync(spaceId, categoryId, page, pageSize);
        return Ok(tasks.Select(t => t.ToDto()));
    }

    [HttpGet("subgroup/{subgroupId:guid}")]
    public async Task<ActionResult<IEnumerable<TaskDto>>> GetBySubgroup(
        [FromRoute] Guid spaceId,
        [FromRoute] Guid subgroupId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var tasks = await taskService.GetTasksBySubgroupAsync(spaceId, subgroupId, page, pageSize);
        return Ok(tasks.Select(t => t.ToDto()));
    }
}
