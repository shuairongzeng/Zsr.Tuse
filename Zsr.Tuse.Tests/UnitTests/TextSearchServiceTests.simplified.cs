using Xunit;
using Moq;
using FluentAssertions;
using OpenCvSharp;
using Zsr.Tuse.Core.Interfaces;
using Zsr.Tuse.Services;
using Zsr.Tuse.Services.Models;

namespace Zsr.Tuse.Tests.UnitTests;

/// <summary>
/// TextSearchService的简化单元测试
/// 适配新的接口设计
/// </summary>
public class TextSearchServiceSimplifiedTests : IDisposable
{
    private readonly Mock<IScreenCapture> _mockScreenCapture;
    private readonly Mock<IImageProcessor> _mockImageProcessor;  
    private readonly Mock<IFontRepository> _mockFontRepository;
    private readonly TextSearchService _service;

    public TextSearchServiceSimplifiedTests()
    {
        _mockScreenCapture = new Mock<IScreenCapture>();
        _mockImageProcessor = new Mock<IImageProcessor>();
        _mockFontRepository = new Mock<IFontRepository>();
        _service = new TextSearchService(
            _mockScreenCapture.Object,
            _mockImageProcessor.Object, 
            _mockFontRepository.Object);
    }

    [Fact]
    public async Task LoadFontAsync_ValidPath_ShouldReturnTrue()
    {
        // Arrange
        string fontPath = "valid_font.json";
        var mockFontData = new Dictionary<char, byte[]>
        {
            ['A'] = new byte[] { 1, 2, 3, 4, 5 },
            ['B'] = new byte[] { 6, 7, 8, 9, 10 }
        };

        _mockFontRepository
            .Setup(x => x.LoadFontAsync(fontPath))
            .ReturnsAsync(mockFontData);

        // Act
        var result = await _service.LoadFontAsync(fontPath);

        // Assert
        result.Should().BeTrue();
        _service.IsFontLoaded.Should().BeTrue();
    }

    [Fact] 
    public async Task FindTextAsync_WithoutLoadedFont_ShouldThrowException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.FindTextAsync(0, 0, 100, 100, "test", "ffffff-000000", 0.8));
    }

    [Fact]
    public async Task FindTextAsync_ValidInput_ShouldReturnResult()
    {
        // Arrange
        // 首先加载字体
        var mockFontData = new Dictionary<char, byte[]>
        {
            ['t'] = new byte[] { 1, 2, 3 },
            ['e'] = new byte[] { 4, 5, 6 },
            ['s'] = new byte[] { 7, 8, 9 }
        };

        _mockFontRepository
            .Setup(x => x.LoadFontAsync(It.IsAny<string>()))
            .ReturnsAsync(mockFontData);

        await _service.LoadFontAsync("font.json");

        // 设置模拟行为
        var screenImage = new Mat(100, 100, MatType.CV_8UC3);
        _mockScreenCapture
            .Setup(x => x.CaptureRegion(0, 0, 100, 100))
            .Returns(screenImage);

        _mockImageProcessor
            .Setup(x => x.ApplyColorFilterAsync(It.IsAny<byte[]>(), "ffffff-000000"))
            .ReturnsAsync(new byte[] { 1, 2, 3, 4 });

        _mockImageProcessor
            .Setup(x => x.FindTemplateAsync(It.IsAny<byte[]>(), It.IsAny<byte[]>(), 0.8))
            .ReturnsAsync((10, 20, 0.9));

        // Act
        var result = await _service.FindTextAsync(0, 0, 100, 100, "t", "ffffff-000000", 0.8);

        // Assert
        result.Should().NotBeNull();
        result.IsFound.Should().BeTrue();
        result.X.Should().Be(10);
        result.Y.Should().Be(20);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task LoadFontAsync_InvalidPath_ShouldThrowException(string fontPath)
    {
        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.LoadFontAsync(fontPath));
    }

    [Theory]
    [InlineData("", "ffffff-000000", 0.8)]
    [InlineData(null, "ffffff-000000", 0.8)]
    [InlineData("test", "", 0.8)]
    [InlineData("test", null, 0.8)]
    [InlineData("test", "ffffff-000000", -0.1)]
    [InlineData("test", "ffffff-000000", 1.1)]
    public async Task FindTextAsync_InvalidParameters_ShouldThrowException(
        string textToFind, string colorFormat, double similarity)
    {
        // Arrange - 先加载字体以通过字体检查
        _mockFontRepository
            .Setup(x => x.LoadFontAsync(It.IsAny<string>()))
            .ReturnsAsync(new Dictionary<char, byte[]> { ['A'] = new byte[] { 1 } });

        await _service.LoadFontAsync("font.json");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.FindTextAsync(0, 0, 100, 100, textToFind, colorFormat, similarity));
    }

    public void Dispose()
    {
        _service?.Dispose();
    }
}