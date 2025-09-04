using OpenCvSharp;
using Zsr.Tuse.Core.Interfaces;
using Zsr.Tuse.Services.Models;
using Zsr.Tuse.Services.Helpers;

namespace Zsr.Tuse.Services;

/// <summary>
/// 文本搜索服务
/// 负责在屏幕截图中查找指定的文本
/// </summary>
public class TextSearchService : ITextSearchService
{
    private readonly IScreenCapture _screenCapture;
    private readonly IImageProcessor _imageProcessor;
    private readonly IFontRepository _fontRepository;
    private Dictionary<char, Mat>? _fontLibrary;
    private bool _disposed = false;

    public TextSearchService(
        IScreenCapture screenCapture, 
        IImageProcessor imageProcessor,
        IFontRepository fontRepository)
    {
        _screenCapture = screenCapture ?? throw new ArgumentNullException(nameof(screenCapture));
        _imageProcessor = imageProcessor ?? throw new ArgumentNullException(nameof(imageProcessor));
        _fontRepository = fontRepository ?? throw new ArgumentNullException(nameof(fontRepository));
    }

    /// <summary>
    /// 是否已加载字库
    /// </summary>
    public bool IsFontLoaded => _fontLibrary != null && _fontLibrary.Count > 0;

    /// <summary>
    /// 加载字库文件
    /// </summary>
    /// <param name="fontPath">字库文件路径</param>
    /// <returns>是否成功加载</returns>
    public async Task<bool> LoadFontAsync(string fontPath)
    {
        if (string.IsNullOrWhiteSpace(fontPath))
        {
            throw new ArgumentException("字库路径不能为空", nameof(fontPath));
        }

        try
        {
            var fontData = await _fontRepository.LoadFontAsync(fontPath);
            _fontLibrary = ImageConverter.ConvertFontDictionary(fontData);
            return _fontLibrary != null && _fontLibrary.Count > 0;
        }
        catch (Exception)
        {
            _fontLibrary = null;
            return false;
        }
    }

    /// <summary>
    /// 在指定区域查找文本
    /// </summary>
    /// <param name="x">区域起始X坐标</param>
    /// <param name="y">区域起始Y坐标</param>
    /// <param name="width">区域宽度</param>
    /// <param name="height">区域高度</param>
    /// <param name="textToFind">要查找的文本（支持用|分隔的多个选项）</param>
    /// <param name="colorFormat">颜色格式</param>
    /// <param name="similarity">相似度阈值 (0.0 - 1.0)</param>
    /// <returns>搜索结果</returns>
    public async Task<TextSearchResult> FindTextAsync(
        int x, int y, int width, int height,
        string textToFind, string colorFormat, double similarity)
    {
        ValidateParameters(textToFind, colorFormat, similarity);

        if (!IsFontLoaded)
        {
            throw new InvalidOperationException("字库未加载，请先调用LoadFontAsync方法");
        }

        try
        {
            // 1. 截取屏幕区域
            using var screenImage = _screenCapture.CaptureRegion(x, y, width, height);
            var screenImageBytes = ImageConverter.MatToByteArray(screenImage);
            
            // 2. 图像预处理
            var processedImageBytes = await _imageProcessor.ApplyColorFilterAsync(screenImageBytes, colorFormat);

            // 3. 解析搜索选项（支持用|分隔的多个选项）
            var searchOptions = textToFind.Split('|', StringSplitOptions.RemoveEmptyEntries);

            // 4. 依次尝试每个搜索选项
            foreach (var option in searchOptions)
            {
                var result = await SearchSingleTextAsync(processedImageBytes, option.Trim(), similarity);
                if (result.IsFound)
                {
                    // 调整坐标到原始屏幕坐标系
                    return new TextSearchResult(
                        result.X + x, 
                        result.Y + y, 
                        true, 
                        result.Confidence, 
                        option.Trim());
                }
            }

            // 未找到任何选项
            return TextSearchResult.NotFound;
        }
        catch (Exception)
        {
            return TextSearchResult.NotFound;
        }
    }

    /// <summary>
    /// 搜索单个文本
    /// </summary>
    private async Task<TextSearchResult> SearchSingleTextAsync(byte[] processedImageBytes, string text, double similarity)
    {
        if (string.IsNullOrEmpty(text))
            return TextSearchResult.NotFound;

        // 单字符搜索
        if (text.Length == 1)
        {
            return await SearchSingleCharacterAsync(processedImageBytes, text[0], similarity);
        }

        // 多字符搜索
        return await SearchMultipleCharactersAsync(processedImageBytes, text, similarity);
    }

    /// <summary>
    /// 搜索单个字符
    /// </summary>
    private async Task<TextSearchResult> SearchSingleCharacterAsync(byte[] processedImageBytes, char character, double similarity)
    {
        if (!_fontLibrary!.TryGetValue(character, out Mat? template))
        {
            return TextSearchResult.NotFound;
        }

        var templateBytes = ImageConverter.MatToByteArray(template);
        var result = await _imageProcessor.FindTemplateAsync(processedImageBytes, templateBytes, similarity);
        
        if (result.X >= 0 && result.Y >= 0)
        {
            return new TextSearchResult(result.X, result.Y, true, result.Confidence, character.ToString());
        }

        return TextSearchResult.NotFound;
    }

    /// <summary>
    /// 搜索多个字符组成的文本
    /// </summary>
    private async Task<TextSearchResult> SearchMultipleCharactersAsync(byte[] processedImageBytes, string text, double similarity)
    {
        // 查找第一个字符
        var firstCharResult = await SearchSingleCharacterAsync(processedImageBytes, text[0], similarity);
        if (!firstCharResult.IsFound)
        {
            return TextSearchResult.NotFound;
        }

        // 对于多字符文本，需要验证后续字符
        // 由于新的接口简化了，这里采用简化的实现：逐字符查找
        double totalConfidence = firstCharResult.Confidence;
        int validCharCount = 1;

        for (int i = 1; i < text.Length; i++)
        {
            var charResult = await SearchSingleCharacterAsync(processedImageBytes, text[i], similarity);
            if (charResult.IsFound)
            {
                totalConfidence += charResult.Confidence;
                validCharCount++;
            }
        }

        // 如果找到了足够多的字符（超过一半），认为找到了文本
        if (validCharCount >= Math.Ceiling(text.Length / 2.0))
        {
            return new TextSearchResult(
                firstCharResult.X, 
                firstCharResult.Y, 
                true, 
                totalConfidence / validCharCount, 
                text);
        }

        return TextSearchResult.NotFound;
    }

    private void ValidateParameters(string textToFind, string colorFormat, double similarity)
    {
        if (string.IsNullOrWhiteSpace(textToFind))
            throw new ArgumentException("搜索文本不能为空", nameof(textToFind));

        if (string.IsNullOrWhiteSpace(colorFormat))
            throw new ArgumentException("颜色格式不能为空", nameof(colorFormat));

        if (similarity < 0.0 || similarity > 1.0)
            throw new ArgumentException("相似度必须在0.0到1.0之间", nameof(similarity));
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
            if (_fontLibrary != null)
            {
                foreach (var mat in _fontLibrary.Values)
                {
                    mat?.Dispose();
                }
                _fontLibrary.Clear();
                _fontLibrary = null;
            }
            _disposed = true;
        }
    }
}