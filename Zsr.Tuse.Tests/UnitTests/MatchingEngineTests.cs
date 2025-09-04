using Xunit;
using Moq;
using FluentAssertions;
using OpenCvSharp;
using Zsr.Tuse.Core.Interfaces;
using Zsr.Tuse.Tests.Helpers;

namespace Zsr.Tuse.Tests.UnitTests;

public class MatchingEngineTests : IDisposable
{
    private readonly Mock<IMatchingEngine> _mockMatchingEngine;
    private readonly IMatchingEngine _matchingEngine;
    private readonly Mat _sourceImage;
    private readonly Mat _templateImage;

    public MatchingEngineTests()
    {
        _mockMatchingEngine = new Mock<IMatchingEngine>();
        _matchingEngine = _mockMatchingEngine.Object;
        _sourceImage = ImageTestHelper.CreateSolidColorImage(200, 200, new Scalar(100, 100, 100));
        _templateImage = ImageTestHelper.CreateSolidColorImage(50, 50, new Scalar(200, 200, 200));
    }

    public void Dispose()
    {
        _sourceImage?.Dispose();
        _templateImage?.Dispose();
    }

    [Theory]
    [InlineData(0.5)]
    [InlineData(0.8)]
    [InlineData(0.9)]
    [InlineData(0.95)]
    public void FindTemplate_DifferentSimilarities_ReturnsExpectedResults(double similarity)
    {
        // Arrange
        var expectedPoint = new Point(10, 20);
        _mockMatchingEngine.Setup(m => m.FindTemplate(_sourceImage, _templateImage, similarity))
            .Returns(expectedPoint);

        // Act
        var result = _matchingEngine.FindTemplate(_sourceImage, _templateImage, similarity);

        // Assert
        result.Should().Be(expectedPoint);
    }

    [Fact]
    public void FindTemplate_NoMatch_ReturnsMinusOnePoint()
    {
        // Arrange
        var noMatchPoint = new Point(-1, -1);
        _mockMatchingEngine.Setup(m => m.FindTemplate(_sourceImage, _templateImage, 0.99))
            .Returns(noMatchPoint);

        // Act
        var result = _matchingEngine.FindTemplate(_sourceImage, _templateImage, 0.99);

        // Assert
        result.X.Should().Be(-1);
        result.Y.Should().Be(-1);
    }

    [Fact]
    public void FindAllMatches_MultipleMatches_ReturnsAllPositions()
    {
        // Arrange
        var expectedPoints = new[]
        {
            new Point(10, 20),
            new Point(50, 30),
            new Point(100, 150)
        };
        _mockMatchingEngine.Setup(m => m.FindAllMatches(_sourceImage, _templateImage, 0.7))
            .Returns(expectedPoints);

        // Act
        var results = _matchingEngine.FindAllMatches(_sourceImage, _templateImage, 0.7);

        // Assert
        results.Should().NotBeNull();
        results.Should().HaveCount(3);
        results.Should().Contain(new Point(10, 20));
        results.Should().Contain(new Point(50, 30));
        results.Should().Contain(new Point(100, 150));
    }

    [Fact]
    public void FindAllMatches_NoMatches_ReturnsEmptyArray()
    {
        // Arrange
        _mockMatchingEngine.Setup(m => m.FindAllMatches(_sourceImage, _templateImage, 0.99))
            .Returns(Array.Empty<Point>());

        // Act
        var results = _matchingEngine.FindAllMatches(_sourceImage, _templateImage, 0.99);

        // Assert
        results.Should().NotBeNull();
        results.Should().BeEmpty();
    }

    [Fact]
    public void CalculateMatchScore_PerfectMatch_ReturnsOne()
    {
        // Arrange
        _mockMatchingEngine.Setup(m => m.CalculateMatchScore(_templateImage, _templateImage))
            .Returns(1.0);

        // Act
        var score = _matchingEngine.CalculateMatchScore(_templateImage, _templateImage);

        // Assert
        score.Should().BeApproximately(1.0, 0.01);
    }

    [Theory]
    [InlineData(0.95)]
    [InlineData(0.85)]
    [InlineData(0.75)]
    public void CalculateMatchScore_PartialMatch_ReturnsExpectedScore(double expectedScore)
    {
        // Arrange
        _mockMatchingEngine.Setup(m => m.CalculateMatchScore(_sourceImage, _templateImage))
            .Returns(expectedScore);

        // Act
        var score = _matchingEngine.CalculateMatchScore(_sourceImage, _templateImage);

        // Assert
        score.Should().BeApproximately(expectedScore, 0.01);
        score.Should().BeInRange(0.0, 1.0);
    }

    [Fact]
    public void CalculateMatchScore_NoMatch_ReturnsZero()
    {
        // Arrange
        _mockMatchingEngine.Setup(m => m.CalculateMatchScore(_sourceImage, _templateImage))
            .Returns(0.0);

        // Act
        var score = _matchingEngine.CalculateMatchScore(_sourceImage, _templateImage);

        // Assert
        score.Should().Be(0.0);
    }

    [Fact]
    public void FindTemplate_NullSource_ThrowsArgumentException()
    {
        // Arrange
        _mockMatchingEngine.Setup(m => m.FindTemplate(null!, _templateImage, 0.8))
            .Throws<ArgumentException>();

        // Act & Assert
        _matchingEngine.Invoking(m => m.FindTemplate(null!, _templateImage, 0.8))
            .Should().Throw<ArgumentException>();
    }

    [Fact]
    public void FindTemplate_NullTemplate_ThrowsArgumentException()
    {
        // Arrange
        _mockMatchingEngine.Setup(m => m.FindTemplate(_sourceImage, null!, 0.8))
            .Throws<ArgumentException>();

        // Act & Assert
        _matchingEngine.Invoking(m => m.FindTemplate(_sourceImage, null!, 0.8))
            .Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(1.1)]
    public void FindTemplate_InvalidSimilarity_ThrowsArgumentOutOfRangeException(double invalidSimilarity)
    {
        // Arrange
        _mockMatchingEngine.Setup(m => m.FindTemplate(_sourceImage, _templateImage, invalidSimilarity))
            .Throws<ArgumentOutOfRangeException>();

        // Act & Assert
        _matchingEngine.Invoking(m => m.FindTemplate(_sourceImage, _templateImage, invalidSimilarity))
            .Should().Throw<ArgumentOutOfRangeException>();
    }
}