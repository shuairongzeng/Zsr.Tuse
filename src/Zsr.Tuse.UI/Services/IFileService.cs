namespace Zsr.Tuse.UI.Services;

public interface IFileService
{
    Task<string?> OpenFileAsync(string filter = "");
    Task<string?> SaveFileAsync(string filter = "", string? defaultName = null);
    Task<byte[]?> ReadFileAsync(string filePath);
    Task WriteFileAsync(string filePath, byte[] data);
    Task<bool> FileExistsAsync(string filePath);
}