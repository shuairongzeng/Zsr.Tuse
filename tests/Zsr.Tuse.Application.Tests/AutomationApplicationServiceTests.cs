using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using Zsr.Tuse.Application.DTOs;
using Zsr.Tuse.Application.Services;
using Zsr.Tuse.Services;
using Zsr.Tuse.Services.Models;

namespace Zsr.Tuse.Application.Tests;

/// <summary>
/// AutomationApplicationService的单元测试
/// 使用TDD方法开发，确保所有功能正确实现
/// </summary>
public class AutomationApplicationServiceTests
{
    private readonly Mock<ITextSearchService> _mockTextSearchService;
    private readonly Mock<IFontBuildingService> _mockFontBuildingService;
    private readonly Mock<ILogger<AutomationApplicationService>> _mockLogger;
    private readonly AutomationApplicationService _service;

    public AutomationApplicationServiceTests()
    {
        _mockTextSearchService = new Mock<ITextSearchService>();
        _mockFontBuildingService = new Mock<IFontBuildingService>();
        _mockLogger = new Mock<ILogger<AutomationApplicationService>>();
        
        // 这里先创建一个假的服务实例，稍后会实现真实的类
        _service = new AutomationApplicationService(
            _mockTextSearchService.Object,
            _mockFontBuildingService.Object,
            _mockLogger.Object);
    }

    [Fact]
    public async Task SearchTextAsync_ValidRequest_ReturnsSearchResult()
    {
        // Arrange
        var request = new SearchRequestDto
        {
            X = 100,
            Y = 200,
            Width = 800,
            Height = 600,
            Text = "测试文本",
            ColorFormat = "e6c89b-000000",
            Similarity = 0.9,
            FontPath = "test_font.json"
        };

        var expectedResult = new TextSearchResult(150, 250, true, 0.95, "测试文本");
        _mockTextSearchService
            .Setup(x => x.LoadFontAsync("test_font.json"))
            .ReturnsAsync(true);
        _mockTextSearchService
            .Setup(x => x.IsFontLoaded)
            .Returns(true);
        _mockTextSearchService
            .Setup(x => x.FindTextAsync(100, 200, 800, 600, "测试文本", "e6c89b-000000", 0.9))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _service.SearchTextAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.IsFound.Should().BeTrue();
        result.X.Should().Be(150);
        result.Y.Should().Be(250);
        result.Confidence.Should().Be(0.95);
        result.MatchedText.Should().Be("测试文本");
        result.ErrorMessage.Should().BeNull();
    }

    [Fact]
    public async Task SearchTextAsync_InvalidRequest_ReturnsError()
    {
        // Arrange
        var request = new SearchRequestDto
        {
            Text = "", // 无效的空文本
            ColorFormat = "e6c89b-000000",
            Similarity = 0.9
        };

        // Act
        var result = await _service.SearchTextAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.IsFound.Should().BeFalse();
        result.ErrorMessage.Should().NotBeNull();
    }

    [Fact]
    public async Task BuildFontLibraryAsync_ValidRequest_ReturnsBuildResult()
    {
        // Arrange
        var request = new FontBuildRequestDto
        {
            ImagePath = "test_font.png",
            CharacterSet = "0123456789",
            OutputPath = "output_font.json"
        };

        _mockFontBuildingService
            .Setup(x => x.BuildFontFromImageAsync("test_font.png", "0123456789", "output_font.json"))
            .ReturnsAsync(true);

        // Act
        var result = await _service.BuildFontLibraryAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        result.CharacterCount.Should().BeGreaterThan(0);
        result.OutputPath.Should().Be("output_font.json");
        result.ErrorMessage.Should().BeNull();
    }

    [Fact]
    public async Task ValidateFontLibraryAsync_ExistingFont_ReturnsTrue()
    {
        // Arrange
        var fontPath = "valid_font.json";
        _mockTextSearchService
            .Setup(x => x.LoadFontAsync(fontPath))
            .ReturnsAsync(true);

        // Act
        var result = await _service.ValidateFontLibraryAsync(fontPath);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task GetSystemStatusAsync_ReturnsSystemStatus()
    {
        // Arrange
        _mockTextSearchService
            .Setup(x => x.IsFontLoaded)
            .Returns(true);

        // Act
        var result = await _service.GetSystemStatusAsync();

        // Assert
        result.Should().NotBeNull();
        result.IsReady.Should().BeTrue();
        result.IsFontLoaded.Should().BeTrue();
        result.Version.Should().NotBeEmpty();
    }
}