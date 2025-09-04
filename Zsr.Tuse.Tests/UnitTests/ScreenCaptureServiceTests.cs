using OpenCvSharp;
using Xunit;
using FluentAssertions;
using Zsr.Tuse.Core.Interfaces;
using Zsr.Tuse.Infrastructure.ScreenCapture;

namespace Zsr.Tuse.Tests.UnitTests;

/// <summary>
/// 屏幕截图服务测试 - 遵循TDD方法
/// </summary>
public class ScreenCaptureServiceTests
{
    [Fact]
    public void CaptureRegion_ValidRegion_ShouldReturnMatWithCorrectSize()
    {
        // Arrange
        var screenCapture = CreateScreenCaptureService();
        int x = 0, y = 0, width = 100, height = 100;

        // Act
        using var result = screenCapture.CaptureRegion(x, y, width, height);

        // Assert
        result.Should().NotBeNull("截图结果不应为空");
        result.Width.Should().Be(width, "截图宽度应该与指定宽度一致");
        result.Height.Should().Be(height, "截图高度应该与指定高度一致");
        result.Type().Should().Be(MatType.CV_8UC3, "截图应该是3通道BGR格式");
    }

    [Fact]
    public void CaptureFullScreen_ShouldReturnValidMat()
    {
        // Arrange
        var screenCapture = CreateScreenCaptureService();

        // Act
        using var result = screenCapture.CaptureFullScreen();

        // Assert
        result.Should().NotBeNull("全屏截图结果不应为空");
        result.Width.Should().BeGreaterThan(0, "全屏截图宽度应大于0");
        result.Height.Should().BeGreaterThan(0, "全屏截图高度应大于0");
        result.Type().Should().Be(MatType.CV_8UC3, "截图应该是3通道BGR格式");
    }

    [Theory]
    [InlineData(-1, 0, 100, 100)]
    [InlineData(0, -1, 100, 100)]
    [InlineData(0, 0, 0, 100)]
    [InlineData(0, 0, 100, 0)]
    public void CaptureRegion_InvalidRegion_ShouldThrowArgumentException(int x, int y, int width, int height)
    {
        // Arrange
        var screenCapture = CreateScreenCaptureService();

        // Act & Assert
        var act = () => screenCapture.CaptureRegion(x, y, width, height);
        act.Should().Throw<ArgumentException>("无效的区域参数应该抛出ArgumentException");
    }

    private IScreenCapture CreateScreenCaptureService()
    {
        // 绿色阶段：返回实际实现让测试通过
        return new WindowsScreenCaptureService();
    }
}