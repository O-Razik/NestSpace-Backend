using ChatNotifyService.ABS.IRepositories;
using ChatNotifyService.ABS.Models;
using ChatNotifyService.DAL.Data;
using MongoDB.Driver;

namespace ChatNotifyService.DAL.Repositories;

public class FileNoteRepository(ChatNotifyDbContext context) : IFileNoteRepository
{
    public async Task<IEnumerable<FileNote>> GetAllAsync(Guid spaceId, int page, int pageSize)
    {
        return await context.FileNotes
            .Find(f => f.SpaceId == spaceId)
            .SortByDescending(f => f.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync();
    }

    public async Task<FileNote?> GetByIdAsync(Guid fileId)
    {
        return await context.FileNotes.Find(f => f.Id == fileId).FirstOrDefaultAsync();
    }

    public async Task<FileNote> CreateAsync(FileNote fileNote)
    {
        await context.FileNotes.InsertOneAsync(fileNote);
        return fileNote;
    }

    public async Task<FileNote?> UpdateAsync(FileNote fileNote)
    {
        return await context.FileNotes.FindOneAndReplaceAsync(
            f => f.Id == fileNote.Id,
            fileNote,
            new FindOneAndReplaceOptions<FileNote> { ReturnDocument = ReturnDocument.After });
    }

    public async Task<bool> DeleteAsync(Guid fileId)
    {
        var result = await context.FileNotes.DeleteOneAsync(f => f.Id == fileId);
        return result.DeletedCount > 0;
    }

    public async Task<bool> DeleteBySpaceIdAsync(Guid spaceId)
    {
        var result = await context.FileNotes.DeleteManyAsync(f => f.SpaceId == spaceId);
        return result.DeletedCount > 0;
    }
}
