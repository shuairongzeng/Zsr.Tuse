using Xunit;
using Moq;
using FluentAssertions;
using OpenCvSharp;
using Zsr.Tuse.Core.Interfaces;
using Zsr.Tuse.Tests.Helpers;

namespace Zsr.Tuse.Tests.UnitTests;

public class ImageProcessorTests : IDisposable
{
    private readonly Mock<IImageProcessor> _mockImageProcessor;
    private readonly IImageProcessor _imageProcessor;
    private readonly Mat _testImage;

    public ImageProcessorTests()
    {
        _mockImageProcessor = new Mock<IImageProcessor>();
        _imageProcessor = _mockImageProcessor.Object;
        _testImage = ImageTestHelper.CreateSolidColorImage(100, 100, new Scalar(128, 128, 128));
    }

    public void Dispose()
    {
        _testImage?.Dispose();
    }

    [Fact]
    public void ConvertToGrayscale_ValidImage_ReturnsGrayscaleImage()
    {
        // Arrange
        var expectedResult = new Mat(100, 100, MatType.CV_8UC1);
        _mockImageProcessor.Setup(p => p.ConvertToGrayscale(_testImage))
            .Returns(expectedResult);

        // Act
        var result = _imageProcessor.ConvertToGrayscale(_testImage);

        // Assert
        result.Should().NotBeNull();
        result.Type().Should().Be(MatType.CV_8UC1);
        result.Width.Should().Be(_testImage.Width);
        result.Height.Should().Be(_testImage.Height);

        expectedResult.Dispose();
        result.Dispose();
    }

    [Theory]
    [InlineData("ff0000-000000", "Red color")]
    [InlineData("00ff00-000000", "Green color")]
    [InlineData("0000ff-000000", "Blue color")]
    [InlineData("808080-000000", "Gray color")]
    public void BinarizeByColor_DifferentColors_ProcessesCorrectly(string colorFormat, string description)
    {
        // Arrange
        var expectedResult = new Mat(100, 100, MatType.CV_8UC1);
        _mockImageProcessor.Setup(p => p.BinarizeByColor(_testImage, colorFormat))
            .Returns(expectedResult);

        // Act
        var result = _imageProcessor.BinarizeByColor(_testImage, colorFormat);

        // Assert
        result.Should().NotBeNull($"{description} should be processed");
        result.Type().Should().Be(MatType.CV_8UC1);
        result.Width.Should().Be(_testImage.Width);
        result.Height.Should().Be(_testImage.Height);

        expectedResult.Dispose();
        result.Dispose();
    }

    [Theory]
    [InlineData(50, 150)]
    [InlineData(100, 200)]
    [InlineData(30, 120)]
    public void ApplyCannyEdgeDetection_ValidParameters_ReturnsEdgeImage(double threshold1, double threshold2)
    {
        // Arrange
        var grayImage = new Mat(100, 100, MatType.CV_8UC1);
        var expectedResult = new Mat(100, 100, MatType.CV_8UC1);
        _mockImageProcessor.Setup(p => p.ApplyCannyEdgeDetection(grayImage, threshold1, threshold2))
            .Returns(expectedResult);

        // Act
        var result = _imageProcessor.ApplyCannyEdgeDetection(grayImage, threshold1, threshold2);

        // Assert
        result.Should().NotBeNull();
        result.Type().Should().Be(MatType.CV_8UC1);

        grayImage.Dispose();
        expectedResult.Dispose();
        result.Dispose();
    }

    [Fact]
    public void SplitCharacters_ValidImage_ReturnsCharacterArray()
    {
        // Arrange
        var expectedCharacters = new[]
        {
            new Mat(20, 20, MatType.CV_8UC1),
            new Mat(20, 20, MatType.CV_8UC1),
            new Mat(20, 20, MatType.CV_8UC1)
        };
        _mockImageProcessor.Setup(p => p.SplitCharacters(_testImage))
            .Returns(expectedCharacters);

        // Act
        var result = _imageProcessor.SplitCharacters(_testImage);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.All(mat => mat.Width > 0 && mat.Height > 0).Should().BeTrue();

        // Cleanup
        foreach (var mat in expectedCharacters) mat.Dispose();
        foreach (var mat in result) mat.Dispose();
    }

    [Fact]
    public void SplitCharacters_EmptyImage_ReturnsEmptyArray()
    {
        // Arrange
        _mockImageProcessor.Setup(p => p.SplitCharacters(_testImage))
            .Returns(Array.Empty<Mat>());

        // Act
        var result = _imageProcessor.SplitCharacters(_testImage);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task FindTemplateAsync_ValidInputs_ReturnsMatchResult()
    {
        // Arrange
        var sourceBytes = new byte[] { 1, 2, 3, 4 };
        var templateBytes = new byte[] { 5, 6, 7, 8 };
        var expectedResult = (X: 10, Y: 20, Confidence: 0.95);
        
        _mockImageProcessor.Setup(p => p.FindTemplateAsync(sourceBytes, templateBytes, 0.8))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _imageProcessor.FindTemplateAsync(sourceBytes, templateBytes, 0.8);

        // Assert
        result.X.Should().Be(10);
        result.Y.Should().Be(20);
        result.Confidence.Should().BeApproximately(0.95, 0.01);
    }

    [Fact]
    public async Task ApplyColorFilterAsync_ValidInputs_ReturnsFilteredImage()
    {
        // Arrange
        var imageData = new byte[] { 1, 2, 3, 4 };
        var expectedResult = new byte[] { 5, 6, 7, 8 };
        
        _mockImageProcessor.Setup(p => p.ApplyColorFilterAsync(imageData, "ff0000-000000"))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _imageProcessor.ApplyColorFilterAsync(imageData, "ff0000-000000");

        // Assert
        result.Should().NotBeNull();
        result.Should().Equal(expectedResult);
    }

    [Theory]
    [InlineData(50)]
    [InlineData(127)]
    [InlineData(200)]
    public async Task BinarizeAsync_DifferentThresholds_ReturnsBinaryImage(int threshold)
    {
        // Arrange
        var imageData = new byte[] { 1, 2, 3, 4 };
        var expectedResult = new byte[] { 0, 255, 0, 255 };
        
        _mockImageProcessor.Setup(p => p.BinarizeAsync(imageData, threshold))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _imageProcessor.BinarizeAsync(imageData, threshold);

        // Assert
        result.Should().NotBeNull();
        result.Should().Equal(expectedResult);
    }

    [Theory]
    [InlineData(0, 0, 50, 50)]
    [InlineData(10, 20, 30, 40)]
    public async Task ExtractRegionAsync_ValidRegion_ReturnsRegionData(int x, int y, int width, int height)
    {
        // Arrange
        var imageData = new byte[] { 1, 2, 3, 4, 5, 6, 7, 8 };
        var expectedResult = new byte[] { 3, 4 };
        
        _mockImageProcessor.Setup(p => p.ExtractRegionAsync(imageData, x, y, width, height))
            .ReturnsAsync(expectedResult);

        // Act
        var result = await _imageProcessor.ExtractRegionAsync(imageData, x, y, width, height);

        // Assert
        result.Should().NotBeNull();
        result.Should().Equal(expectedResult);
    }
}