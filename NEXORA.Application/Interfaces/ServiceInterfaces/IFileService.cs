namespace NEXORA.Application.Interfaces.ServiceInterfaces;

public interface IFileService
{
    Task<string> SaveFileAsync(Stream file, string fileName, string folder);
    Task DeleteFileAsync(string filePath);
}