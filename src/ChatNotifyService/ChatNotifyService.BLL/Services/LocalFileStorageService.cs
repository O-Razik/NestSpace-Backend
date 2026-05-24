using ChatNotifyService.ABS.IServices;
using Microsoft.Extensions.Configuration;

namespace ChatNotifyService.BLL.Services;

public class LocalFileStorageService : IFileStorageService
{
    private readonly string _basePath;

    public LocalFileStorageService(IConfiguration configuration)
    {
        _basePath = configuration["LocalStorage:BasePath"] ?? "./uploads";
        Directory.CreateDirectory(_basePath);
    }

    public async Task<string> UploadAsync(Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        var uniqueName = $"{Guid.NewGuid()}_{fileName}";
        var filePath = Path.Combine(_basePath, uniqueName);

        await using var fs = File.Create(filePath);
        await fileStream.CopyToAsync(fs, cancellationToken);

        return uniqueName;
    }

    public Task<Stream?> OpenReadAsync(string storageUrl, CancellationToken cancellationToken = default)
    {
        var filePath = Path.Combine(_basePath, storageUrl);
        if (!File.Exists(filePath))
        {
            return Task.FromResult<Stream?>(null);
        }
        Stream stream = File.OpenRead(filePath);
        return Task.FromResult<Stream?>(stream);
    }

    public Task DeleteAsync(string storageUrl, CancellationToken cancellationToken = default)
    {
        var filePath = Path.Combine(_basePath, storageUrl);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
        return Task.CompletedTask;
    }
}
