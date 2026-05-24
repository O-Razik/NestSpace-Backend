using UserSpaceService.ABS.IServices;
using UserSpaceService.BLL.Localization;

namespace UserSpaceService.API.Services;

public class AvatarService(IWebHostEnvironment env, ITranslator t) : IAvatarService
{
    private static readonly string[] AllowedExtensions = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxFileSizeBytes = 5 * 1024 * 1024; // 5 MB

    public async Task<string> SaveAvatarAsync(Stream fileStream, string fileName, long fileSize, string category, Guid entityId)
    {
        var ext = Path.GetExtension(fileName).ToLowerInvariant();

        if (!AllowedExtensions.Contains(ext))
        {
            throw new InvalidOperationException(t.Get("avatar.invalidType", ext));
        }

        if (fileSize > MaxFileSizeBytes)
        {
            throw new InvalidOperationException(t.Get("avatar.tooLarge", MaxFileSizeBytes / (1024 * 1024)));
        }

        var avatarDir = Path.Combine(GetWebRootPath(), "avatars", category);
        Directory.CreateDirectory(avatarDir);

        var savedFileName = $"{entityId}{ext}";
        var fullPath = Path.Combine(avatarDir, savedFileName);

        await using var output = File.Create(fullPath);
        await fileStream.CopyToAsync(output);

        return $"/avatars/{category}/{savedFileName}";
    }

    public Task DeleteAvatarAsync(string? avatarUrl)
    {
        if (string.IsNullOrEmpty(avatarUrl))
        {
            return Task.CompletedTask;
        }

        var fullPath = ResolveDiskPath(avatarUrl);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    public bool AvatarFileExists(string? avatarUrl)
    {
        if (string.IsNullOrEmpty(avatarUrl)) return true;
        if (Uri.TryCreate(avatarUrl, UriKind.Absolute, out _)) return true; // external URL — assume valid
        return File.Exists(ResolveDiskPath(avatarUrl));
    }

    private string ResolveDiskPath(string avatarUrl)
    {
        var relativePath = avatarUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        return Path.Combine(GetWebRootPath(), relativePath);
    }

    private string GetWebRootPath()
    {
        var webRoot = env.WebRootPath;
        if (string.IsNullOrEmpty(webRoot))
        {
            webRoot = Path.Combine(env.ContentRootPath, "wwwroot");
            Directory.CreateDirectory(webRoot);
        }
        return webRoot;
    }
}
