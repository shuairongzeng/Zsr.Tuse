using Xunit;
using FluentAssertions;
using OpenCvSharp;
using Moq;

namespace Zsr.Tuse.TDD.Tests;

/// <summary>
/// TDD演示：第2轮 - Red阶段
/// 添加屏幕截图功能的测试，这将驱动我们创建IScreenCapture接口
/// </summary>
public class ScreenCaptureIntegrationTests
{
    /// <summary>
    /// 测试用例：集成屏幕截图功能
    /// 这个测试驱动我们思考：TextFinder需要依赖IScreenCapture来获取屏幕图像
    /// </summary>
    [Fact]
    public void FindText_WithScreenCapture_ShouldCaptureAndSearch()
    {
        // Arrange - 准备Mock依赖
        var mockScreenCapture = new Mock<IScreenCapture>();
        var mockImageProcessor = new Mock<IImageProcessor>();
        
        // 模拟屏幕截图返回一个测试图像
        var testImage = CreateTestImage("Hello");
        var searchRegion = new Rect(0, 0, 100, 50);
        
        mockScreenCapture
            .Setup(sc => sc.CaptureRegion(searchRegion))
            .Returns(testImage);
            
        // 模拟图像处理返回处理后的图像
        mockImageProcessor
            .Setup(ip => ip.ProcessImage(It.IsAny<Mat>(), "ffffff-000000"))
            .Returns(testImage);
        
        // 创建带依赖注入的TextFinder
        var finder = new TextFinder(mockScreenCapture.Object, mockImageProcessor.Object);
        
        // Act
        var result = finder.FindText(searchRegion, "Hello", "ffffff-000000", 0.8);
        
        // Assert
        result.Should().NotBeNull();
        // 验证调用了屏幕截图
        mockScreenCapture.Verify(sc => sc.CaptureRegion(searchRegion), Times.Once);
        // 验证调用了图像处理
        mockImageProcessor.Verify(ip => ip.ProcessImage(It.IsAny<Mat>(), "ffffff-000000"), Times.Once);
    }

    /// <summary>
    /// 测试用例：屏幕截图失败的情况
    /// </summary>
    [Fact]
    public void FindText_ScreenCaptureFails_ShouldReturnNotFound()
    {
        // Arrange
        var mockScreenCapture = new Mock<IScreenCapture>();
        var mockImageProcessor = new Mock<IImageProcessor>();
        
        // 模拟屏幕截图失败
        mockScreenCapture
            .Setup(sc => sc.CaptureRegion(It.IsAny<Rect>()))
            .Returns((Mat)null);
        
        var finder = new TextFinder(mockScreenCapture.Object, mockImageProcessor.Object);
        
        // Act
        var result = finder.FindText(new Rect(0, 0, 100, 50), "Hello", "ffffff-000000", 0.8);
        
        // Assert
        result.Should().NotBeNull();
        result.IsFound.Should().BeFalse();
    }

    private Mat CreateTestImage(string text)
    {
        // 创建一个简单的测试图像
        var testImage = new Mat(50, 100, MatType.CV_8UC3, new Scalar(255, 255, 255));
        // 这里可以添加文本渲染，但为了演示目的，我们使用空白图像
        return testImage;
    }
}

/// <summary>
/// TDD驱动设计：屏幕截图接口
/// 这个接口是通过测试需求驱动出来的
/// </summary>
public interface IScreenCapture
{
    /// <summary>
    /// 截取屏幕指定区域
    /// </summary>
    /// <param name="region">要截取的区域</param>
    /// <returns>截取的图像，失败时返回null</returns>
    Mat CaptureRegion(Rect region);
}

/// <summary>
/// TDD驱动设计：图像处理接口
/// 用于颜色过滤和预处理
/// </summary>
public interface IImageProcessor
{
    /// <summary>
    /// 处理图像（颜色过滤、二值化等）
    /// </summary>
    /// <param name="image">原始图像</param>
    /// <param name="colorFormat">颜色格式</param>
    /// <returns>处理后的图像</returns>
    Mat ProcessImage(Mat image, string colorFormat);
}