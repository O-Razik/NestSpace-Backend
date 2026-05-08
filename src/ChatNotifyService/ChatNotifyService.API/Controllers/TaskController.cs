using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatNotifyService.API.Controllers;

/// <summary>
/// Controller for managing tasks within a space, allowing creation, retrieval, updating, and deletion of tasks associated with a specific space.
/// </summary>
/// <param name="taskService"></param>
[Authorize]
[Route("api/space/{spaceId:guid}/tasks")]
[ApiController]
public class TaskController(
    ITaskService taskService) : ControllerBase
{
    /// <summary>
    /// Gets a paginated list of all tasks in the specified space. By default, archived tasks are excluded.
    /// </summary>
    /// <param name="spaceId"></param>
    /// <param name="page"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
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

    /// <summary>
    /// Gets a specific task by its ID.
    /// </summary>
    /// <param name="taskId"></param>
    /// <returns></returns>
    [HttpGet("{taskId:guid}")]
    public async Task<ActionResult<TaskDto>> GetById([FromRoute] Guid taskId)
    {
        var task = await taskService.GetTaskByIdAsync(taskId);
        return task is null ? NotFound() : Ok(task.ToDto());
    }

    /// <summary>
    /// Creates a new task in the specified space. The authenticated user will be set as the creator.
    /// </summary>
    /// <param name="spaceId"></param>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create(
        [FromRoute] Guid spaceId,
        [FromBody] TaskCreateDto dto)
    {
        dto.SpaceId = spaceId;
        var created = await taskService.CreateTaskAsync(dto);
        return Created($"api/space/{spaceId}/tasks/{created.Id}", created.ToDto());
    }

    /// <summary>
    /// Updates an existing task by its ID.
    /// Only the fields provided in the update DTO will be updated; other fields will remain unchanged.
    /// </summary>
    /// <param name="taskId"></param>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPut("{taskId:guid}")]
    public async Task<ActionResult<TaskDto>> Update(
        [FromRoute] Guid taskId,
        [FromBody] TaskUpdateDto dto)
    {
        var updated = await taskService.UpdateTaskAsync(taskId, dto);
        return updated is null ? NotFound() : Ok(updated.ToDto());
    }

    /// <summary>
    /// Deletes a specific task by its ID.
    /// </summary>
    /// <param name="taskId"></param>
    /// <returns></returns>
    [HttpDelete("{taskId:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid taskId)
    {
        var deleted = await taskService.DeleteTaskAsync(taskId);
        return deleted ? NoContent() : NotFound();
    }
}
