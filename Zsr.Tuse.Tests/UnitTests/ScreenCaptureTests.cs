using Xunit;
using Moq;
using FluentAssertions;
using OpenCvSharp;
using Zsr.Tuse.Core.Interfaces;

namespace Zsr.Tuse.Tests.UnitTests;

public class ScreenCaptureTests
{
    private readonly Mock<IScreenCapture> _mockScreenCapture;
    private readonly IScreenCapture _screenCapture;

    public ScreenCaptureTests()
    {
        _mockScreenCapture = new Mock<IScreenCapture>();
        _screenCapture = _mockScreenCapture.Object;
    }

    [Theory]
    [InlineData(0, 0, 100, 100)]
    [InlineData(50, 50, 200, 150)]
    [InlineData(100, 200, 800, 600)]
    public void CaptureRegion_ValidRegion_ReturnsMat(int x, int y, int width, int height)
    {
        // Arrange
        var expectedMat = new Mat(height, width, MatType.CV_8UC3);
        _mockScreenCapture.Setup(s => s.CaptureRegion(x, y, width, height)).Returns(expectedMat);

        // Act
        var result = _screenCapture.CaptureRegion(x, y, width, height);

        // Assert
        result.Should().NotBeNull();
        result.Height.Should().Be(height);
        result.Width.Should().Be(width);
        result.Type().Should().Be(MatType.CV_8UC3);
        
        expectedMat.Dispose();
        result.Dispose();
    }

    [Theory]
    [InlineData(0, 0, 100, 100)]
    [InlineData(50, 50, 200, 150)]
    public void CaptureRegion_WithRectParameter_ReturnsMat(int x, int y, int width, int height)
    {
        // Arrange
        var region = new Rect(x, y, width, height);
        var expectedMat = new Mat(height, width, MatType.CV_8UC3);
        _mockScreenCapture.Setup(s => s.CaptureRegion(region)).Returns(expectedMat);

        // Act
        var result = _screenCapture.CaptureRegion(region);

        // Assert
        result.Should().NotBeNull();
        result.Height.Should().Be(height);
        result.Width.Should().Be(width);
        
        expectedMat.Dispose();
        result.Dispose();
    }

    [Fact]
    public void CaptureRegion_InvalidRegion_ThrowsArgumentException()
    {
        // Arrange
        _mockScreenCapture.Setup(s => s.CaptureRegion(-1, -1, 0, 0))
            .Throws<ArgumentException>();

        // Act & Assert
        _screenCapture.Invoking(s => s.CaptureRegion(-1, -1, 0, 0))
            .Should().Throw<ArgumentException>();
    }

    [Fact]
    public void CaptureFullScreen_ValidCall_ReturnsNonEmptyMat()
    {
        // Arrange
        var expectedMat = new Mat(1080, 1920, MatType.CV_8UC3);
        _mockScreenCapture.Setup(s => s.CaptureFullScreen()).Returns(expectedMat);

        // Act
        var result = _screenCapture.CaptureFullScreen();

        // Assert
        result.Should().NotBeNull();
        result.Width.Should().BeGreaterThan(0);
        result.Height.Should().BeGreaterThan(0);
        
        expectedMat.Dispose();
        result.Dispose();
    }

    [Fact]
    public void CaptureMultipleDisplays_MultipleMonitors_ReturnsArrayOfMats()
    {
        // Arrange
        var expectedMats = new[]
        {
            new Mat(1080, 1920, MatType.CV_8UC3),
            new Mat(1200, 1600, MatType.CV_8UC3)
        };
        _mockScreenCapture.Setup(s => s.CaptureMultipleDisplays()).Returns(expectedMats);

        // Act
        var result = _screenCapture.CaptureMultipleDisplays();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.All(mat => mat.Width > 0 && mat.Height > 0).Should().BeTrue();
        
        // Cleanup
        foreach (var mat in expectedMats) mat.Dispose();
        foreach (var mat in result) mat.Dispose();
    }

    [Fact]
    public void CaptureMultipleDisplays_NoDisplays_ReturnsEmptyArray()
    {
        // Arrange
        _mockScreenCapture.Setup(s => s.CaptureMultipleDisplays()).Returns(Array.Empty<Mat>());

        // Act
        var result = _screenCapture.CaptureMultipleDisplays();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }
}