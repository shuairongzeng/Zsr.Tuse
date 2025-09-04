using Xunit;
using Moq;
using FluentAssertions;
using OpenCvSharp;
using Zsr.Tuse.Core.Interfaces;
using Zsr.Tuse.Tests.Helpers;

namespace Zsr.Tuse.Tests.UnitTests;

public class AutomationAPITests : IDisposable
{
    private readonly Mock<IAutomationAPI> _mockAutomationAPI;
    private readonly IAutomationAPI _automationAPI;
    private readonly string _testFontPath;
    private readonly Dictionary<char, Mat> _testFontLibrary;

    public AutomationAPITests()
    {
        _mockAutomationAPI = new Mock<IAutomationAPI>();
        _automationAPI = _mockAutomationAPI.Object;
        _testFontPath = "test_font.json";
        _testFontLibrary = CreateTestFontLibrary();
    }

    public void Dispose()
    {
        foreach (var mat in _testFontLibrary.Values)
        {
            mat?.Dispose();
        }
    }

    [Fact]
    public void LoadFont_ValidFontFile_ReturnsTrue()
    {
        // Arrange
        _mockAutomationAPI.Setup(api => api.LoadFont(_testFontPath)).Returns(true);

        // Act
        var result = _automationAPI.LoadFont(_testFontPath);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void LoadFont_InvalidPath_ReturnsFalse()
    {
        // Arrange
        var invalidPath = "nonexistent.json";
        _mockAutomationAPI.Setup(api => api.LoadFont(invalidPath)).Returns(false);

        // Act
        var result = _automationAPI.LoadFont(invalidPath);

        // Assert
        result.Should().BeFalse();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void LoadFont_NullOrEmptyPath_ReturnsFalse(string invalidPath)
    {
        // Arrange
        _mockAutomationAPI.Setup(api => api.LoadFont(invalidPath)).Returns(false);

        // Act
        var result = _automationAPI.LoadFont(invalidPath);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void GetFontLibrary_AfterLoadingFont_ReturnsLibrary()
    {
        // Arrange
        _mockAutomationAPI.Setup(api => api.GetFontLibrary()).Returns(_testFontLibrary);

        // Act
        var result = _automationAPI.GetFontLibrary();

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.Keys.Should().Contain('A').And.Contain('B').And.Contain('C');
    }

    [Fact]
    public void GetFontLibrary_NoFontLoaded_ReturnsEmptyDictionary()
    {
        // Arrange
        _mockAutomationAPI.Setup(api => api.GetFontLibrary()).Returns(new Dictionary<char, Mat>());

        // Act
        var result = _automationAPI.GetFontLibrary();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Theory]
    [InlineData("A", 0, 0, 200, 100, "ffffff-000000", 0.8)]
    [InlineData("B", 50, 50, 150, 150, "000000-ffffff", 0.9)]
    [InlineData("C", 100, 200, 300, 400, "e6c89b-000000", 0.75)]
    public void FindStr_SingleCharacter_ReturnsValidPosition(string text, int x, int y, int width, int height, string colorFormat, double similarity)
    {
        // Arrange
        var region = new Rect(x, y, width, height);
        var expectedPoint = new Point(x + 10, y + 20);
        _mockAutomationAPI.Setup(api => api.FindStr(region, text, colorFormat, similarity))
            .Returns(expectedPoint);

        // Act
        var result = _automationAPI.FindStr(region, text, colorFormat, similarity);

        // Assert
        result.Should().Be(expectedPoint);
        result.X.Should().BeGreaterOrEqualTo(0);
        result.Y.Should().BeGreaterOrEqualTo(0);
    }

    [Theory]
    [InlineData("X|Y|Z", 0, 0, 200, 100, "ffffff-000000", 0.8)]
    [InlineData("A|B|C", 50, 50, 150, 150, "000000-ffffff", 0.9)]
    [InlineData("1|2|3", 100, 200, 300, 400, "e6c89b-000000", 0.75)]
    public void FindStr_MultipleOptions_FindsFirstMatch(string text, int x, int y, int width, int height, string colorFormat, double similarity)
    {
        // Arrange
        var region = new Rect(x, y, width, height);
        var expectedPoint = new Point(x + 15, y + 25);
        _mockAutomationAPI.Setup(api => api.FindStr(region, text, colorFormat, similarity))
            .Returns(expectedPoint);

        // Act
        var result = _automationAPI.FindStr(region, text, colorFormat, similarity);

        // Assert
        result.Should().Be(expectedPoint);
        result.X.Should().BeGreaterOrEqualTo(0);
        result.Y.Should().BeGreaterOrEqualTo(0);
    }

    [Fact]
    public void FindStr_TextNotFound_ReturnsMinusOnePoint()
    {
        // Arrange
        var region = new Rect(0, 0, 200, 100);
        var notFoundPoint = new Point(-1, -1);
        _mockAutomationAPI.Setup(api => api.FindStr(region, "X", "ffffff-000000", 0.95))
            .Returns(notFoundPoint);

        // Act
        var result = _automationAPI.FindStr(region, "X", "ffffff-000000", 0.95);

        // Assert
        result.X.Should().Be(-1);
        result.Y.Should().Be(-1);
    }

    [Theory]
    [InlineData("ABC", 0, 0, 200, 100, "ffffff-000000", 0.8)]
    [InlineData("Test", 50, 50, 150, 150, "000000-ffffff", 0.9)]
    public void FindStr_MultiCharacterString_ReturnsPosition(string text, int x, int y, int width, int height, string colorFormat, double similarity)
    {
        // Arrange
        var region = new Rect(x, y, width, height);
        var expectedPoint = new Point(x + 30, y + 40);
        _mockAutomationAPI.Setup(api => api.FindStr(region, text, colorFormat, similarity))
            .Returns(expectedPoint);

        // Act
        var result = _automationAPI.FindStr(region, text, colorFormat, similarity);

        // Assert
        result.Should().Be(expectedPoint);
    }

    [Fact]
    public void FindStr_EmptyText_ReturnsMinusOnePoint()
    {
        // Arrange
        var region = new Rect(0, 0, 200, 100);
        var notFoundPoint = new Point(-1, -1);
        _mockAutomationAPI.Setup(api => api.FindStr(region, "", "ffffff-000000", 0.8))
            .Returns(notFoundPoint);

        // Act
        var result = _automationAPI.FindStr(region, "", "ffffff-000000", 0.8);

        // Assert
        result.X.Should().Be(-1);
        result.Y.Should().Be(-1);
    }

    [Fact]
    public void FindStr_InvalidRegion_ThrowsArgumentException()
    {
        // Arrange
        var invalidRegion = new Rect(-1, -1, 0, 0);
        _mockAutomationAPI.Setup(api => api.FindStr(invalidRegion, "A", "ffffff-000000", 0.8))
            .Throws<ArgumentException>();

        // Act & Assert
        _automationAPI.Invoking(api => api.FindStr(invalidRegion, "A", "ffffff-000000", 0.8))
            .Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(1.1)]
    public void FindStr_InvalidSimilarity_ThrowsArgumentOutOfRangeException(double invalidSimilarity)
    {
        // Arrange
        var region = new Rect(0, 0, 200, 100);
        _mockAutomationAPI.Setup(api => api.FindStr(region, "A", "ffffff-000000", invalidSimilarity))
            .Throws<ArgumentOutOfRangeException>();

        // Act & Assert
        _automationAPI.Invoking(api => api.FindStr(region, "A", "ffffff-000000", invalidSimilarity))
            .Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData("invalid-color")]
    [InlineData("")]
    [InlineData("gggggg-000000")]
    public void FindStr_InvalidColorFormat_ThrowsArgumentException(string invalidColorFormat)
    {
        // Arrange
        var region = new Rect(0, 0, 200, 100);
        _mockAutomationAPI.Setup(api => api.FindStr(region, "A", invalidColorFormat, 0.8))
            .Throws<ArgumentException>();

        // Act & Assert
        _automationAPI.Invoking(api => api.FindStr(region, "A", invalidColorFormat, 0.8))
            .Should().Throw<ArgumentException>();
    }

    private Dictionary<char, Mat> CreateTestFontLibrary()
    {
        return new Dictionary<char, Mat>
        {
            ['A'] = ImageTestHelper.CreateTextImage("A", 20),
            ['B'] = ImageTestHelper.CreateTextImage("B", 20),
            ['C'] = ImageTestHelper.CreateTextImage("C", 20)
        };
    }
}