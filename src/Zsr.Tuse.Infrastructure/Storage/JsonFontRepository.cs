using System.Text.Json;
using Zsr.Tuse.Core.Interfaces;

namespace Zsr.Tuse.Infrastructure.Storage;

/// <summary>
/// JSON格式字库存储实现
/// </summary>
public class JsonFontRepository : IFontRepository, IDisposable
{
    private bool _disposed = false;

    /// <summary>
    /// 加载字库
    /// </summary>
    public async Task<Dictionary<char, byte[]>> LoadFontAsync(string fontPath)
    {
        if (!File.Exists(fontPath))
        {
            throw new FileNotFoundException($"字库文件不存在: {fontPath}");
        }

        var json = await File.ReadAllTextAsync(fontPath);
        var fontData = JsonSerializer.Deserialize<Dictionary<string, string>>(json);

        if (fontData == null)
        {
            throw new InvalidOperationException("无效的字库文件格式");
        }

        var result = new Dictionary<char, byte[]>();
        foreach (var kvp in fontData)
        {
            if (kvp.Key.Length == 1) // 确保是单个字符
            {
                var imageBytes = Convert.FromBase64String(kvp.Value);
                result[kvp.Key[0]] = imageBytes;
            }
        }

        return result;
    }

    /// <summary>
    /// 保存字库
    /// </summary>
    public async Task SaveFontAsync(string fontPath, Dictionary<char, byte[]> fontData)
    {
        var saveData = new Dictionary<string, string>();
        
        foreach (var kvp in fontData)
        {
            var base64String = Convert.ToBase64String(kvp.Value);
            saveData[kvp.Key.ToString()] = base64String;
        }

        var json = JsonSerializer.Serialize(saveData, new JsonSerializerOptions 
        { 
            WriteIndented = true 
        });

        // 确保目录存在
        var directory = Path.GetDirectoryName(fontPath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await File.WriteAllTextAsync(fontPath, json);
    }

    /// <summary>
    /// 检查字库文件是否存在
    /// </summary>
    public Task<bool> FontExistsAsync(string fontPath)
    {
        return Task.FromResult(File.Exists(fontPath));
    }

    /// <summary>
    /// 从图像构建字库
    /// </summary>
    public async Task<Dictionary<char, byte[]>> BuildFontFromImageAsync(
        string imagePath, string characterSet)
    {
        // 这是一个简化实现，实际应该使用OpenCV进行字符分割
        // 为了演示目的，这里返回一个模拟的字库
        var result = new Dictionary<char, byte[]>();

        if (!File.Exists(imagePath))
        {
            throw new FileNotFoundException($"源图片文件不存在: {imagePath}");
        }

        // 读取原始图像
        var sourceImageBytes = await File.ReadAllBytesAsync(imagePath);
        
        // 模拟字符分割：为每个字符创建一个小的图像片段
        // 实际实现需要使用OpenCV进行轮廓检测和字符分割
        for (int i = 0; i < characterSet.Length; i++)
        {
            char c = characterSet[i];
            
            // 创建一个16x16的模拟字符图像
            // 实际实现会从源图像中提取真实的字符区域
            var mockCharacterImage = CreateMockCharacterImage(c);
            result[c] = mockCharacterImage;
        }

        return result;
    }

    /// <summary>
    /// 创建模拟字符图像（仅用于演示）
    /// </summary>
    private byte[] CreateMockCharacterImage(char character)
    {
        // 返回一个简单的PNG图像字节数组
        // 实际实现会从源图像中提取真实字符
        var mockPngHeader = new byte[] 
        {
            0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, // PNG signature
            // 简化的PNG数据...
        };
        
        // 这里应该生成一个真实的PNG图像
        // 为了简化，返回一个固定的字节数组
        return Enumerable.Range(0, 100).Select(x => (byte)(x % 256)).ToArray();
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            // 没有需要释放的资源
            _disposed = true;
        }
    }
}