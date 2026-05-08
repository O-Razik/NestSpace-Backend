using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.API.Helpers;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatNotifyService.API.Controllers;

/// <summary>
/// Controller for managing simple notes and file notes within a space.
/// </summary>
/// <param name="noteService"></param>
/// <param name="getUserHelper"></param>
[Authorize]
[Route("api/space/{spaceId:guid}/notes")]
[ApiController]
public class NoteController(
    INoteService noteService,
    GetUserHelper getUserHelper) : ControllerBase
{

    /// <summary>
    /// Gets a paginated list of all simple notes in the specified space. By default, archived notes are excluded.
    /// </summary>
    /// <param name="spaceId"></param>
    /// <param name="includeArchived"></param>
    /// <param name="page"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<NoteDto>>> GetAll(
        [FromRoute] Guid spaceId,
        [FromQuery] bool includeArchived = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var notes = await noteService.GetAllNotesAsync(spaceId, includeArchived, page, pageSize);
        return Ok(notes.Select(n => n.ToDto()));
    }

    /// <summary>
    /// Gets a specific simple note by its ID.
    /// </summary>
    /// <param name="noteId"></param>
    /// <returns></returns>
    [HttpGet("{noteId:guid}")]
    public async Task<ActionResult<NoteDto>> GetById([FromRoute] Guid noteId)
    {
        var note = await noteService.GetNoteByIdAsync(noteId);
        return note is null ? NotFound() : Ok(note.ToDto());
    }

    /// <summary>
    /// Creates a new simple note in the specified space. The authenticated user will be set as the author.
    /// </summary>
    /// <param name="spaceId"></param>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ActionResult<NoteDto>> Create(
        [FromRoute] Guid spaceId,
        [FromBody] NoteCreateDto dto)
    {
        var authorId = getUserHelper.GetCurrentUserId();
        dto.SpaceId = spaceId;
        var created = await noteService.CreateNoteAsync(dto, authorId);
        return Created($"api/space/{spaceId}/notes/{created.Id}", created.ToDto());
    }

    /// <summary>
    /// Updates an existing simple note. Only the fields provided in the DTO will be updated. The author and space cannot be changed.
    /// </summary>
    /// <param name="noteId"></param>
    /// <param name="dto"></param>
    /// <returns></returns>
    [HttpPut("{noteId:guid}")]
    public async Task<ActionResult<NoteDto>> Update(
        [FromRoute] Guid noteId,
        [FromBody] NoteUpdateDto dto)
    {
        var updated = await noteService.UpdateNoteAsync(noteId, dto);
        return updated is null ? NotFound() : Ok(updated.ToDto());
    }

    /// <summary>
    /// Toggles the archived status of a simple note. If the note is currently archived, it will be unarchived, and vice versa.
    /// </summary>
    /// <param name="noteId"></param>
    /// <returns></returns>
    [HttpPatch("{noteId:guid}/archive")]
    public async Task<ActionResult<NoteDto>> ToggleArchive([FromRoute] Guid noteId)
    {
        var updated = await noteService.ToggleArchiveAsync(noteId);
        return updated is null ? NotFound() : Ok(updated.ToDto());
    }

    /// <summary>
    /// Deletes a simple note by its ID. This action is irreversible. If the note does not exist, a 404 Not Found response will be returned.
    /// </summary>
    /// <param name="noteId"></param>
    /// <returns></returns>
    [HttpDelete("{noteId:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid noteId)
    {
        var deleted = await noteService.DeleteNoteAsync(noteId);
        return deleted ? NoContent() : NotFound();
    }

    // ── File notes ────────────────────────────────────────────────────────────

    /// <summary>
    /// Gets a paginated list of all file notes in the specified space.
    /// By default, archived notes are excluded.
    /// If the space does not exist, a 404 Not Found response will be returned.
    /// </summary>
    /// <param name="spaceId"></param>
    /// <param name="page"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    [HttpGet("files")]
    public async Task<ActionResult<IEnumerable<FileNoteDto>>> GetAllFiles(
        [FromRoute] Guid spaceId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        Guard.AgainstEmptyGuid(spaceId);
        var files = await noteService.GetAllFileNotesAsync(spaceId, page, pageSize);
        return Ok(files.Select(f => f.ToDto()));
    }

    /// <summary>
    /// Gets a specific file note by its ID.
    /// </summary>
    /// <param name="fileId"></param>
    /// <returns></returns>
    [HttpGet("files/{fileId:guid}")]
    public async Task<ActionResult<FileNoteDto>> GetFileById([FromRoute] Guid fileId)
    {
        var file = await noteService.GetFileNoteByIdAsync(fileId);
        return file is null ? NotFound() : Ok(file.ToDto());
    }

    /// <summary>
    /// Uploads a new file note to the specified space.
    /// The file must be provided as multipart/form-data.
    /// </summary>
    /// <param name="spaceId"></param>
    /// <param name="file"></param>
    /// <param name="tags"></param>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    [HttpPost("files")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<FileNoteDto>> Upload(
        [FromRoute] Guid spaceId,
        IFormFile file,
        [FromForm] IList<string>? tags = null,
        CancellationToken cancellationToken = default)
    {
        Guard.AgainstEmptyGuid(spaceId);
        if (file.Length == 0)
        {
            return BadRequest("File is required.");
        }

        var authorId = getUserHelper.GetCurrentUserId();
        await using var stream = file.OpenReadStream();

        var created = await noteService.UploadFileNoteAsync(new FileNoteCreateDto
        {
            SpaceId = spaceId,
            AuthorId = authorId,
            File = stream,
            FileName = file.FileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            Tags = tags ?? []
        }, cancellationToken);

        return Created($"api/space/{spaceId}/notes/files/{created.Id}", created.ToDto());
    }

    /// <summary>
    /// Deletes a file note by its ID.
    /// </summary>
    /// <param name="fileId"></param>
    /// <returns></returns>
    [HttpDelete("files/{fileId:guid}")]
    public async Task<IActionResult> DeleteFile([FromRoute] Guid fileId)
    {
        var deleted = await noteService.DeleteFileNoteAsync(fileId);
        return deleted ? NoContent() : NotFound();
    }
}
