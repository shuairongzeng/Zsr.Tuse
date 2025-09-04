using Xunit;
using FluentAssertions;
using OpenCvSharp;
using Moq;

namespace Zsr.Tuse.TDD.Tests;

/// <summary>
/// TDD演示：第3轮 - Red阶段
/// 添加真正的文本匹配功能测试
/// </summary>
public class TextMatchingTests
{
    /// <summary>
    /// 测试用例：应该能找到真实的文本
    /// 这个测试迫使我们实现真正的模板匹配功能
    /// </summary>
    [Fact]
    public void FindText_WithRealTemplate_ShouldFindText()
    {
        // Arrange
        var mockScreenCapture = new Mock<IScreenCapture>();
        var mockImageProcessor = new Mock<IImageProcessor>();
        var mockTemplateMatching = new Mock<ITemplateMatching>();
        var mockFontLibrary = new Mock<IFontLibrary>();
        
        // 创建包含"Hello"文本的模拟图像
        var screenImage = CreateImageWithText("Hello");
        var processedImage = CreateBinaryImage();
        
        mockScreenCapture
            .Setup(sc => sc.CaptureRegion(It.IsAny<Rect>()))
            .Returns(screenImage);
            
        mockImageProcessor
            .Setup(ip => ip.ProcessImage(It.IsAny<Mat>(), It.IsAny<string>()))
            .Returns(processedImage);
            
        // 模拟字体库返回字符模板
        var hTemplate = CreateCharTemplate('H');
        mockFontLibrary
            .Setup(fl => fl.GetCharTemplate('H'))
            .Returns(hTemplate);
            
        // 模拟模板匹配找到文本
        var matchResult = new TemplateMatchResult
        {
            IsFound = true,
            Position = new Point(10, 20),
            Confidence = 0.95,
            MatchedText = "Hello"  // 添加MatchedText
        };
        
        mockTemplateMatching
            .Setup(tm => tm.FindText(It.IsAny<Mat>(), "Hello", It.IsAny<double>()))
            .Returns(matchResult);
        
        var finder = new TextFinder(mockScreenCapture.Object, mockImageProcessor.Object, 
                                  mockTemplateMatching.Object, mockFontLibrary.Object);
        
        // Act
        var result = finder.FindText(new Rect(0, 0, 200, 100), "Hello", "ffffff-000000", 0.8);
        
        // Assert
        result.Should().NotBeNull();
        result.IsFound.Should().BeTrue();
        result.Position.Should().Be(new Point(10, 20));
        result.MatchedText.Should().Be("Hello");
        result.Confidence.Should().Be(0.95);
        
        // 验证所有依赖都被正确调用
        mockScreenCapture.Verify(sc => sc.CaptureRegion(It.IsAny<Rect>()), Times.Once);
        mockImageProcessor.Verify(ip => ip.ProcessImage(It.IsAny<Mat>(), It.IsAny<string>()), Times.Once);
        mockTemplateMatching.Verify(tm => tm.FindText(It.IsAny<Mat>(), "Hello", 0.8), Times.Once);
    }
    
    /// <summary>
    /// 测试用例：多选项文本查找
    /// </summary>
    [Fact]
    public void FindText_MultipleOptions_ShouldFindFirstAvailable()
    {
        // Arrange
        var mockScreenCapture = new Mock<IScreenCapture>();
        var mockImageProcessor = new Mock<IImageProcessor>();
        var mockTemplateMatching = new Mock<ITemplateMatching>();
        var mockFontLibrary = new Mock<IFontLibrary>();
        
        var screenImage = CreateImageWithText("World");
        var processedImage = CreateBinaryImage();
        
        mockScreenCapture.Setup(sc => sc.CaptureRegion(It.IsAny<Rect>())).Returns(screenImage);
        mockImageProcessor.Setup(ip => ip.ProcessImage(It.IsAny<Mat>(), It.IsAny<string>())).Returns(processedImage);
        
        // 模拟第一个选项找不到，第二个选项找到
        mockTemplateMatching
            .Setup(tm => tm.FindText(It.IsAny<Mat>(), "Hello", It.IsAny<double>()))
            .Returns(TemplateMatchResult.NotFound);
            
        mockTemplateMatching
            .Setup(tm => tm.FindText(It.IsAny<Mat>(), "World", It.IsAny<double>()))
            .Returns(new TemplateMatchResult { IsFound = true, Position = new Point(50, 30), Confidence = 0.9, MatchedText = "World" });
        
        var finder = new TextFinder(mockScreenCapture.Object, mockImageProcessor.Object, 
                                  mockTemplateMatching.Object, mockFontLibrary.Object);
        
        // Act
        var result = finder.FindText(new Rect(0, 0, 200, 100), "Hello|World", "ffffff-000000", 0.8);
        
        // Assert
        result.IsFound.Should().BeTrue();
        result.MatchedText.Should().Be("World");
        result.Position.Should().Be(new Point(50, 30));
    }

    private Mat CreateImageWithText(string text)
    {
        var image = new Mat(100, 200, MatType.CV_8UC3, new Scalar(255, 255, 255));
        // 这里可以实际绘制文本，但为了演示目的使用空白图像
        return image;
    }
    
    private Mat CreateBinaryImage()
    {
        return new Mat(100, 200, MatType.CV_8UC1, new Scalar(255));
    }
    
    private Mat CreateCharTemplate(char c)
    {
        return new Mat(20, 15, MatType.CV_8UC1, new Scalar(255));
    }
}

/// <summary>
/// TDD驱动设计：模板匹配接口
/// </summary>
public interface ITemplateMatching
{
    TemplateMatchResult FindText(Mat image, string text, double similarity);
}

/// <summary>
/// TDD驱动设计：字体库接口
/// </summary>
public interface IFontLibrary
{
    Mat GetCharTemplate(char character);
    bool LoadFont(string fontPath);
}

/// <summary>
/// TDD驱动设计：模板匹配结果
/// </summary>
public class TemplateMatchResult
{
    public bool IsFound { get; init; }
    public Point Position { get; init; }
    public double Confidence { get; init; }
    public string MatchedText { get; init; } = string.Empty;

    public static TemplateMatchResult NotFound => new() 
    { 
        IsFound = false, 
        Position = new Point(-1, -1),
        Confidence = 0.0
    };

    public static TemplateMatchResult Found(Point position, string matchedText, double confidence) => new()
    {
        IsFound = true,
        Position = position,
        MatchedText = matchedText,
        Confidence = confidence
    };
}