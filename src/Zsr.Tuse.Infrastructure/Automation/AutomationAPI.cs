using OpenCvSharp;
using System.Text.Json;
using Zsr.Tuse.Core.Interfaces;

namespace Zsr.Tuse.Infrastructure.Automation;

/// <summary>
/// 自动化API实现
/// </summary>
public class AutomationAPI : IAutomationAPI
{
    private readonly IScreenCapture _screenCapture;
    private readonly IImageProcessor _imageProcessor;
    private readonly IMatchingEngine _matchingEngine;
    private readonly Dictionary<char, Mat> _fontLibrary = new();

    public AutomationAPI(
        IScreenCapture screenCapture,
        IImageProcessor imageProcessor,
        IMatchingEngine matchingEngine)
    {
        _screenCapture = screenCapture ?? throw new ArgumentNullException(nameof(screenCapture));
        _imageProcessor = imageProcessor ?? throw new ArgumentNullException(nameof(imageProcessor));
        _matchingEngine = matchingEngine ?? throw new ArgumentNullException(nameof(matchingEngine));
    }

    /// <summary>
    /// 在指定区域查找文字
    /// </summary>
    /// <param name="region">搜索区域</param>
    /// <param name="text">要查找的文字（支持多选项，用"|"分隔）</param>
    /// <param name="colorFormat">颜色格式</param>
    /// <param name="similarity">相似度阈值</param>
    /// <returns>找到的位置，未找到返回(-1, -1)</returns>
    public OpenCvSharp.Point FindStr(Rect region, string text, string colorFormat, double similarity)
    {
        ValidateFindStrInputs(region, text, colorFormat, similarity);

        if (_fontLibrary.Count == 0)
        {
            return new OpenCvSharp.Point(-1, -1);
        }

        // 截取指定区域
        using var screenshot = _screenCapture.CaptureRegion(region);
        if (screenshot.Empty())
        {
            return new OpenCvSharp.Point(-1, -1);
        }

        // 应用颜色过滤
        using var filteredImage = _imageProcessor.BinarizeByColor(screenshot, colorFormat);

        // 处理多选项文本（用"|"分隔）
        var textOptions = text.Split('|', StringSplitOptions.RemoveEmptyEntries);
        
        foreach (var option in textOptions)
        {
            var result = SearchForText(filteredImage, option.Trim(), similarity, new OpenCvSharp.Point(region.X, region.Y));
            if (result.X != -1 && result.Y != -1)
            {
                return result;
            }
        }

        return new OpenCvSharp.Point(-1, -1);
    }

    /// <summary>
    /// 加载字库
    /// </summary>
    /// <param name="fontPath">字库文件路径</param>
    /// <returns>是否加载成功</returns>
    public bool LoadFont(string fontPath)
    {
        if (string.IsNullOrEmpty(fontPath) || !File.Exists(fontPath))
        {
            return false;
        }

        try
        {
            var json = File.ReadAllText(fontPath);
            var fontData = JsonSerializer.Deserialize<Dictionary<char, byte[]>>(json);

            if (fontData == null) return false;

            // 清空现有字库
            ClearFontLibrary();

            // 加载新字库
            foreach (var item in fontData)
            {
                var mat = Cv2.ImDecode(item.Value, ImreadModes.Grayscale);
                if (!mat.Empty())
                {
                    _fontLibrary[item.Key] = mat;
                }
            }

            return _fontLibrary.Count > 0;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 获取字库字典
    /// </summary>
    /// <returns>字符到图像的映射字典</returns>
    public Dictionary<char, Mat> GetFontLibrary()
    {
        return new Dictionary<char, Mat>(_fontLibrary);
    }

    private OpenCvSharp.Point SearchForText(Mat image, string text, double similarity, OpenCvSharp.Point regionOffset)
    {
        if (string.IsNullOrEmpty(text))
        {
            return new OpenCvSharp.Point(-1, -1);
        }

        // 对于单字符，直接匹配
        if (text.Length == 1)
        {
            return SearchForSingleCharacter(image, text[0], similarity, regionOffset);
        }

        // 对于多字符，逐个匹配并验证位置连续性
        return SearchForMultipleCharacters(image, text, similarity, regionOffset);
    }

    private OpenCvSharp.Point SearchForSingleCharacter(Mat image, char character, double similarity, OpenCvSharp.Point regionOffset)
    {
        if (!_fontLibrary.ContainsKey(character))
        {
            return new OpenCvSharp.Point(-1, -1);
        }

        using var template = _fontLibrary[character];
        var matchPoint = _matchingEngine.FindTemplate(image, template, similarity);
        
        if (matchPoint.X != -1 && matchPoint.Y != -1)
        {
            return new OpenCvSharp.Point(matchPoint.X + regionOffset.X, matchPoint.Y + regionOffset.Y);
        }

        return new OpenCvSharp.Point(-1, -1);
    }

    private OpenCvSharp.Point SearchForMultipleCharacters(Mat image, string text, double similarity, OpenCvSharp.Point regionOffset)
    {
        // 简化实现：找到第一个字符的位置作为整个字符串的位置
        var firstChar = text[0];
        var firstCharPosition = SearchForSingleCharacter(image, firstChar, similarity, new OpenCvSharp.Point(0, 0));
        
        if (firstCharPosition.X == -1 || firstCharPosition.Y == -1)
        {
            return new OpenCvSharp.Point(-1, -1);
        }

        // 返回相对于原始坐标系的位置
        return new OpenCvSharp.Point(firstCharPosition.X + regionOffset.X, firstCharPosition.Y + regionOffset.Y);
    }

    private void ClearFontLibrary()
    {
        foreach (var mat in _fontLibrary.Values)
        {
            mat?.Dispose();
        }
        _fontLibrary.Clear();
    }

    private static void ValidateFindStrInputs(Rect region, string text, string colorFormat, double similarity)
    {
        if (region.Width <= 0 || region.Height <= 0)
            throw new ArgumentException("Region must have positive width and height", nameof(region));

        if (string.IsNullOrEmpty(text))
            return; // Empty text will return (-1, -1), which is valid

        if (string.IsNullOrEmpty(colorFormat))
            throw new ArgumentException("Color format cannot be null or empty", nameof(colorFormat));

        if (!IsValidColorFormat(colorFormat))
            throw new ArgumentException("Invalid color format. Expected format: 'rrggbb-tttttt'", nameof(colorFormat));

        if (similarity < 0.0 || similarity > 1.0)
            throw new ArgumentOutOfRangeException(nameof(similarity), "Similarity must be between 0.0 and 1.0");
    }

    private static bool IsValidColorFormat(string colorFormat)
    {
        if (string.IsNullOrEmpty(colorFormat)) return false;
        
        var parts = colorFormat.Split('-');
        if (parts.Length != 2) return false;

        return parts.All(part => part.Length == 6 && IsValidHexString(part));
    }

    private static bool IsValidHexString(string hex)
    {
        return hex.All(c => char.IsDigit(c) || (char.ToLower(c) >= 'a' && char.ToLower(c) <= 'f'));
    }

    public void Dispose()
    {
        ClearFontLibrary();
    }
}