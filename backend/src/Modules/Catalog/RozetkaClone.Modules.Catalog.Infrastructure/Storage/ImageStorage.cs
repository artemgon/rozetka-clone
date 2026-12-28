using Microsoft.AspNetCore.Hosting;
using RozetkaClone.Modules.Catalog.Application.Interfaces;

namespace RozetkaClone.Modules.Catalog.Infrastructure.Storage;

public sealed class LocalImageStorage(IWebHostEnvironment env) : IImageStorage
{
    private readonly string _webRootPath = env.WebRootPath
            ?? Path.Combine(env.ContentRootPath, "wwwroot");

    public async Task<string> SaveAsync(    
        Stream fileStream,
        string originalFileName,
        string folder,
        CancellationToken cancellationToken = default)
    {
        var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        var allowed = new[] { ".png", ".jpg", ".jpeg", ".webp", ".svg" };

        if (!allowed.Contains(extension))
        {
            throw new InvalidOperationException($"Формат файлу '{extension}' не підтримується.");
        }

        var safeFolder = folder.Trim().Trim('/', '\\').ToLowerInvariant();
        var targetDirectory = Path.Combine(_webRootPath, "uploads", safeFolder);

        Directory.CreateDirectory(targetDirectory);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(targetDirectory, fileName);

        await using var outputStream = new FileStream(fullPath, FileMode.Create);
        await fileStream.CopyToAsync(outputStream, cancellationToken);

        return $"/uploads/{safeFolder}/{fileName}";
    }

    public Task DeleteAsync(string imageUrl, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return Task.CompletedTask;
        }

        var relativePath = imageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var fullPath = Path.Combine(_webRootPath, relativePath);

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }
}