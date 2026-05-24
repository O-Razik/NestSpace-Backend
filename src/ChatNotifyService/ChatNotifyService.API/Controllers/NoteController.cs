using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.IServices;
using ChatNotifyService.API.Helpers;
using ChatNotifyService.BLL.Helpers;
using ChatNotifyService.BLL.Mappers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace ChatNotifyService.API.Controllers;

[Authorize]
[Route("api/space/{spaceId:guid}/notes")]
[ApiController]
public class NoteController(
    INoteService noteService,
    IFileStorageService fileStorageService,
    GetUserHelper getUserHelper) : ControllerBase
{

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

    [HttpGet("{noteId:guid}")]
    public async Task<ActionResult<NoteDto>> GetById([FromRoute] Guid noteId)
    {
        var note = await noteService.GetNoteByIdAsync(noteId);
        return note is null ? NotFound() : Ok(note.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<NoteDto>> Create(
        [FromRoute] Guid spaceId,
        [FromBody] NoteCreateDto dto)
    {
        var authorId = getUserHelper.GetCurrentUserId();
        dto.SpaceId = spaceId;
        var created = await noteService.CreateNoteAsync(dto, authorId);
        return Created(new Uri($"api/space/{spaceId}/notes/{created.Id}", UriKind.Relative), created.ToDto());
    }

    [HttpPut("{noteId:guid}")]
    public async Task<ActionResult<NoteDto>> Update(
        [FromRoute] Guid noteId,
        [FromBody] NoteUpdateDto dto)
    {
        var memberId = getUserHelper.GetCurrentUserId();
        var updated = await noteService.UpdateNoteAsync(noteId, dto, memberId);
        return updated is null ? NotFound() : Ok(updated.ToDto());
    }

    [HttpPatch("{noteId:guid}/archive")]
    public async Task<ActionResult<NoteDto>> ToggleArchive([FromRoute] Guid noteId)
    {
        var memberId = getUserHelper.GetCurrentUserId();
        var updated = await noteService.ToggleArchiveAsync(noteId, memberId);
        return updated is null ? NotFound() : Ok(updated.ToDto());
    }

    [HttpDelete("{noteId:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid noteId)
    {
        var memberId = getUserHelper.GetCurrentUserId();
        var deleted = await noteService.DeleteNoteAsync(noteId, memberId);
        return deleted ? NoContent() : NotFound();
    }

    [HttpGet("category/{categoryId:guid}")]
    public async Task<ActionResult<IEnumerable<NoteDto>>> GetByCategory(
        [FromRoute] Guid spaceId,
        [FromRoute] Guid categoryId,
        [FromQuery] bool includeArchived = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var notes = await noteService.GetNotesByCategoryAsync(spaceId, categoryId, includeArchived, page, pageSize);
        return Ok(notes.Select(n => n.ToDto()));
    }

    [HttpGet("subgroup/{subgroupId:guid}")]
    public async Task<ActionResult<IEnumerable<NoteDto>>> GetBySubgroup(
        [FromRoute] Guid spaceId,
        [FromRoute] Guid subgroupId,
        [FromQuery] bool includeArchived = false,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var notes = await noteService.GetNotesBySubgroupAsync(spaceId, subgroupId, includeArchived, page, pageSize);
        return Ok(notes.Select(n => n.ToDto()));
    }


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

    [HttpGet("files/{fileId:guid}")]
    public async Task<ActionResult<FileNoteDto>> GetFileById([FromRoute] Guid fileId)
    {
        var file = await noteService.GetFileNoteByIdAsync(fileId);
        return file is null ? NotFound() : Ok(file.ToDto());
    }

    [HttpPost("files")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<FileNoteDto>> Upload(
        [FromRoute] Guid spaceId,
        IFormFile file,
        [FromForm] Guid categoryId,
        [FromForm] Guid? subgroupId = null,
        [FromForm] IList<string>? tags = null,
        CancellationToken cancellationToken = default)
    {
        Guard.AgainstEmptyGuid(spaceId);
        Guard.AgainstEmptyGuid(categoryId);
        if (file.Length == 0)
        {
            return BadRequest("File is required.");
        }

        var authorId = getUserHelper.GetCurrentUserId();
        await using var stream = file.OpenReadStream();

        var created = await noteService.UploadFileNoteAsync(new FileNoteCreateDto
        {
            SpaceId = spaceId,
            CategoryId = categoryId,
            SubgroupId = subgroupId,
            AuthorId = authorId,
            File = stream,
            FileName = file.FileName,
            ContentType = file.ContentType,
            FileSize = file.Length,
            Tags = tags ?? []
        }, cancellationToken);

        return Created(new Uri($"api/space/{spaceId}/notes/files/{created.Id}", UriKind.Relative), created.ToDto());
    }

    [HttpGet("files/{fileId:guid}/content")]
    public async Task<IActionResult> DownloadFileContent(
        [FromRoute] Guid fileId,
        [FromQuery] bool inline = true,
        CancellationToken cancellationToken = default)
    {
        var fileNote = await noteService.GetFileNoteByIdAsync(fileId);
        if (fileNote is null) return NotFound();

        var stream = await fileStorageService.OpenReadAsync(fileNote.StorageUrl, cancellationToken);
        if (stream is null) return NotFound();

        var contentType = string.IsNullOrWhiteSpace(fileNote.ContentType)
            ? (new FileExtensionContentTypeProvider().TryGetContentType(fileNote.FileName, out var ct) ? ct : "application/octet-stream")
            : fileNote.ContentType;

        if (inline)
        {
            Response.Headers["Content-Disposition"] = $"inline; filename=\"{Uri.EscapeDataString(fileNote.FileName)}\"";
            return File(stream, contentType);
        }
        return File(stream, contentType, fileNote.FileName);
    }

    [HttpPut("files/{fileId:guid}")]
    public async Task<ActionResult<FileNoteDto>> UpdateFile(
        [FromRoute] Guid fileId,
        [FromBody] FileNoteUpdateDto dto)
    {
        Guard.AgainstEmptyGuid(fileId);
        Guard.AgainstNull(dto);
        var memberId = getUserHelper.GetCurrentUserId();
        var updated = await noteService.UpdateFileNoteAsync(fileId, dto, memberId);
        return updated is null ? NotFound() : Ok(updated.ToDto());
    }

    [HttpDelete("files/{fileId:guid}")]
    public async Task<IActionResult> DeleteFile([FromRoute] Guid fileId)
    {
        var memberId = getUserHelper.GetCurrentUserId();
        var deleted = await noteService.DeleteFileNoteAsync(fileId, memberId);
        return deleted ? NoContent() : NotFound();
    }
}
