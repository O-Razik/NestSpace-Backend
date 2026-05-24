using ChatNotifyService.ABS.Dtos;
using ChatNotifyService.ABS.IHelpers;
using ChatNotifyService.ABS.IServices;
using NestSpace.Contracts.Enums;
using NestSpace.Contracts.Events.Space;

namespace ChatNotifyService.BLL.Helpers;

public class SpaceActivityLogHelper(
    ISpaceActivityLogService service,
    IRealtimeBroadcaster broadcaster,
    IDateTimeProvider dateTimeProvider)
{
    public async Task LogAsync(Guid spaceId, Guid memberId, string type, IDictionary<string, string> @params)
    {
        var dto = new SpaceActivityLogCreateDto
        {
            SpaceId = spaceId,
            MemberId = memberId,
            Type = type,
            Params = new Dictionary<string, string>(@params)
        };

        await service.CreateActivityLogAsync(dto);

        await broadcaster.BroadcastSpaceActivityAsync(new SpaceActivityLogEvent
        {
            SpaceId = spaceId,
            MemberId = memberId,
            Type = type,
            Params = dto.Params,
            ActivityAt = dateTimeProvider.UtcNow
        });
    }

    public Task LogChatCreatedAsync(Guid spaceId, Guid memberId, Guid chatId, string chatName) =>
        LogAsync(spaceId, memberId, ActivityLogType.ChatCreated,
            new Dictionary<string, string> { ["chatId"] = chatId.ToString(), ["chatName"] = chatName });

    public Task LogChatUpdatedAsync(Guid spaceId, Guid memberId, Guid chatId, string chatName) =>
        LogAsync(spaceId, memberId, ActivityLogType.ChatUpdated,
            new Dictionary<string, string> { ["chatId"] = chatId.ToString(), ["chatName"] = chatName });

    public Task LogChatDeletedAsync(Guid spaceId, Guid memberId, Guid chatId, string chatName) =>
        LogAsync(spaceId, memberId, ActivityLogType.ChatDeleted,
            new Dictionary<string, string> { ["chatId"] = chatId.ToString(), ["chatName"] = chatName });

    public Task LogNoteCreatedAsync(Guid spaceId, Guid memberId, Guid noteId, string title) =>
        LogAsync(spaceId, memberId, ActivityLogType.NoteCreated,
            new Dictionary<string, string> { ["noteId"] = noteId.ToString(), ["title"] = title });

    public Task LogNoteUpdatedAsync(Guid spaceId, Guid memberId, Guid noteId, string title) =>
        LogAsync(spaceId, memberId, ActivityLogType.NoteUpdated,
            new Dictionary<string, string> { ["noteId"] = noteId.ToString(), ["title"] = title });

    public Task LogNoteDeletedAsync(Guid spaceId, Guid memberId, Guid noteId, string title) =>
        LogAsync(spaceId, memberId, ActivityLogType.NoteDeleted,
            new Dictionary<string, string> { ["noteId"] = noteId.ToString(), ["title"] = title });

    public Task LogNoteArchivedAsync(Guid spaceId, Guid memberId, Guid noteId, string title, bool archived) =>
        LogAsync(spaceId, memberId,
            archived ? ActivityLogType.NoteArchived : ActivityLogType.NoteUnarchived,
            new Dictionary<string, string> { ["noteId"] = noteId.ToString(), ["title"] = title });

    public Task LogTaskCreatedAsync(Guid spaceId, Guid memberId, Guid taskId, string title) =>
        LogAsync(spaceId, memberId, ActivityLogType.TaskCreated,
            new Dictionary<string, string> { ["taskId"] = taskId.ToString(), ["title"] = title });

    public Task LogTaskUpdatedAsync(Guid spaceId, Guid memberId, Guid taskId, string title) =>
        LogAsync(spaceId, memberId, ActivityLogType.TaskUpdated,
            new Dictionary<string, string> { ["taskId"] = taskId.ToString(), ["title"] = title });

    public Task LogTaskDeletedAsync(Guid spaceId, Guid memberId, Guid taskId, string title) =>
        LogAsync(spaceId, memberId, ActivityLogType.TaskDeleted,
            new Dictionary<string, string> { ["taskId"] = taskId.ToString(), ["title"] = title });

    public Task LogFileNoteUploadedAsync(Guid spaceId, Guid memberId, Guid fileId, string fileName) =>
        LogAsync(spaceId, memberId, ActivityLogType.FileNoteUploaded,
            new Dictionary<string, string> { ["fileId"] = fileId.ToString(), ["fileName"] = fileName });

    public Task LogFileNoteDeletedAsync(Guid spaceId, Guid memberId, Guid fileId, string fileName) =>
        LogAsync(spaceId, memberId, ActivityLogType.FileNoteDeleted,
            new Dictionary<string, string> { ["fileId"] = fileId.ToString(), ["fileName"] = fileName });

    public Task<bool> DeleteAllLogsAsync(Guid spaceId) =>
        service.DeleteActivityLogsBySpaceIdAsync(spaceId);
}
