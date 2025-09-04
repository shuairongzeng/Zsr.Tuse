using OpenCvSharp;

namespace Zsr.Tuse.TDD.Tests;

/// <summary>
/// TDD演示：第2轮 - Green阶段
/// 添加了依赖注入支持，但仍然保持最简单的实现
/// </summary>
public class TextFinder : ITextFinder
{
    private readonly IScreenCapture? _screenCapture;
    private readonly IImageProcessor? _imageProcessor;
    private readonly ITemplateMatching? _templateMatching;
    private readonly IFontLibrary? _fontLibrary;
    
    // 保持原有的无参构造函数，向后兼容
    public TextFinder()
    {
    }
    
    // 2个依赖的构造函数，向后兼容
    public TextFinder(IScreenCapture screenCapture, IImageProcessor imageProcessor)
    {
        _screenCapture = screenCapture;
        _imageProcessor = imageProcessor;
    }
    
    // 完整的依赖注入构造函数
    public TextFinder(IScreenCapture screenCapture, IImageProcessor imageProcessor, 
                     ITemplateMatching templateMatching, IFontLibrary fontLibrary)
    {
        _screenCapture = screenCapture;
        _imageProcessor = imageProcessor;
        _templateMatching = templateMatching;
        _fontLibrary = fontLibrary;
    }
    
    /// <summary>
    /// TDD演示：第3轮 - Green阶段
    /// 现在支持真正的文本匹配功能
    /// </summary>
    public TextSearchResult FindText(Rect region, string textToFind, string colorFormat, double similarity)
    {
        // 处理无效输入
        if (string.IsNullOrWhiteSpace(textToFind))
        {
            return TextSearchResult.NotFound;
        }
        
        // 如果有屏幕截图服务，尝试截图
        if (_screenCapture != null)
        {
            var screenImage = _screenCapture.CaptureRegion(region);
            if (screenImage == null)
            {
                return TextSearchResult.NotFound;
            }
            
            // 如果有图像处理服务，处理图像
            Mat? processedImage = screenImage;
            if (_imageProcessor != null)
            {
                processedImage = _imageProcessor.ProcessImage(screenImage, colorFormat);
                if (processedImage == null)
                {
                    screenImage.Dispose();
                    return TextSearchResult.NotFound;
                }
            }
            
            // 如果有模板匹配服务，尝试匹配文本
            if (_templateMatching != null)
            {
                // 支持多选项文本查找 "A|B|C"
                var textOptions = textToFind.Split('|');
                
                foreach (var option in textOptions)
                {
                    var matchResult = _templateMatching.FindText(processedImage, option.Trim(), similarity);
                    if (matchResult.IsFound)
                    {
                        // 转换相对位置为绝对位置
                        var absolutePosition = new Point(
                            matchResult.Position.X + region.X,
                            matchResult.Position.Y + region.Y);
                            
                        var result = TextSearchResult.Found(absolutePosition, matchResult.MatchedText, matchResult.Confidence);
                        
                        // 清理资源
                        if (processedImage != screenImage) processedImage.Dispose();
                        screenImage.Dispose();
                        
                        return result;
                    }
                }
            }
            
            // 清理资源
            if (processedImage != screenImage) processedImage.Dispose();
            screenImage.Dispose();
        }
        
        return TextSearchResult.NotFound;
    }
}