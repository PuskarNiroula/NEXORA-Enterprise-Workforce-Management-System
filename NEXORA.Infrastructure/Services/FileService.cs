using Microsoft.AspNetCore.Hosting;
using NEXORA.Application.Interfaces.ServiceInterfaces;

namespace NEXORA.Infrastructure.Services;

public class FileService : IFileService
{
    private readonly string _webRootPath;

    public FileService(IWebHostEnvironment environment)
    {
        _webRootPath = environment.WebRootPath
                      ?? Path.Combine(environment.ContentRootPath, "wwwroot");

        Directory.CreateDirectory(_webRootPath);
    }

    public async Task<string> SaveFileAsync(Stream file, string fileName, string folder)
    {
        var safeFolder = folder.Replace('\\', '/').Trim('/');

        if (string.IsNullOrWhiteSpace(safeFolder) ||
            safeFolder.Split('/').Any(x => x == ".."))
            throw new ArgumentException("Invalid folder path.");

        var extension = Path.GetExtension(fileName);

        var savedFileName = $"{Guid.NewGuid()}{extension}";

        var uploadPath = Path.Combine(
            _webRootPath,
            safeFolder.Replace('/', Path.DirectorySeparatorChar)
        );

        Directory.CreateDirectory(uploadPath);

        var filePath = Path.Combine(uploadPath, savedFileName);

        await using var stream = new FileStream(filePath, FileMode.Create);

        await file.CopyToAsync(stream);

        return $"/{safeFolder}/{savedFileName}";
    }

    public Task DeleteFileAsync(string filePath)
    {
        var relativePath = filePath.TrimStart('/', '\\');

        var fullPath = Path.GetFullPath(
            Path.Combine(_webRootPath, relativePath)
        );

        var rootPath = Path.GetFullPath(_webRootPath)
                       + Path.DirectorySeparatorChar;

        if (!fullPath.StartsWith(rootPath, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Invalid file path.");

        if (File.Exists(fullPath))
            File.Delete(fullPath);

        return Task.CompletedTask;
    }
}