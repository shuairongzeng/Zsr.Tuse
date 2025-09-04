using System.IO;
using System.Windows;

namespace Zsr.Tuse.UI.Services;

public class FileService : IFileService
{
    public async Task<string?> OpenFileAsync(string filter = "")
    {
        return await Task.Run(() =>
        {
            return System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                var dialog = new Microsoft.Win32.OpenFileDialog();
                
                if (!string.IsNullOrEmpty(filter))
                {
                    dialog.Filter = filter;
                }

                return dialog.ShowDialog() == true ? dialog.FileName : null;
            });
        });
    }

    public async Task<string?> SaveFileAsync(string filter = "", string? defaultName = null)
    {
        return await Task.Run(() =>
        {
            return System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                var dialog = new Microsoft.Win32.SaveFileDialog();
                
                if (!string.IsNullOrEmpty(filter))
                {
                    dialog.Filter = filter;
                }
                
                if (!string.IsNullOrEmpty(defaultName))
                {
                    dialog.FileName = defaultName;
                }

                return dialog.ShowDialog() == true ? dialog.FileName : null;
            });
        });
    }

    public async Task<byte[]?> ReadFileAsync(string filePath)
    {
        if (!File.Exists(filePath))
            return null;

        return await File.ReadAllBytesAsync(filePath);
    }

    public async Task WriteFileAsync(string filePath, byte[] data)
    {
        await File.WriteAllBytesAsync(filePath, data);
    }

    public async Task<bool> FileExistsAsync(string filePath)
    {
        return await Task.Run(() => File.Exists(filePath));
    }
}