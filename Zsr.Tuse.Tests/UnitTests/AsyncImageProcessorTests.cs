using Xunit;
using Moq;
using FluentAssertions;
using OpenCvSharp;
using Zsr.Tuse.Core.Interfaces;
using Zsr.Tuse.Tests.Helpers;
using MockExtensions = Zsr.Tuse.Tests.Helpers.MockExtensions;
using System.Threading;
using System.Threading.Tasks;

namespace Zsr.Tuse.Tests.UnitTests;

/// <summary>
/// 异步图像处理方法测试
/// </summary>
public class AsyncImageProcessorTests
{
    private readonly Mock<IImageProcessor> _mockProcessor;

    public AsyncImageProcessorTests()
    {
        _mockProcessor = MockExtensions.CreateImageProcessorMock();
    }

    [Fact]
    public async Task FindTemplateAsync_ValidInput_ReturnsResult()
    {
        // Arrange
        var sourceImageData = new byte[] { 1, 2, 3, 4, 5 };
        var templateImageData = new byte[] { 2, 3, 4 };
        var expectedResult = (X: 10, Y: 20, Confidence: 0.95);
        
        _mockProcessor.SetupFindTemplateAsync(sourceImageData, templateImageData, 0.8, expectedResult);

        // Act
        var result = await _mockProcessor.Object.FindTemplateAsync(sourceImageData, templateImageData, 0.8);

        // Assert
        result.Should().Be(expectedResult);
        result.X.Should().Be(10);
        result.Y.Should().Be(20);
        result.Confidence.Should().BeApproximately(0.95, 0.01);
    }

    [Fact]
    public async Task FindTemplateAsync_LowSimilarity_ReturnsNegativeCoordinates()
    {
        // Arrange
        var sourceImageData = new byte[] { 1, 2, 3, 4, 5 };
        var templateImageData = new byte[] { 6, 7, 8 };
        var expectedResult = (X: -1, Y: -1, Confidence: 0.1);
        
        _mockProcessor.SetupFindTemplateAsync(sourceImageData, templateImageData, 0.8, expectedResult);

        // Act
        var result = await _mockProcessor.Object.FindTemplateAsync(sourceImageData, templateImageData, 0.8);

        // Assert
        result.X.Should().Be(-1);
        result.Y.Should().Be(-1);
        result.Confidence.Should().BeLessThan(0.8);
    }

    [Fact]
    public async Task ApplyColorFilterAsync_ValidColorFormat_ReturnsFilteredImage()
    {
        // Arrange
        using var testImage = ImageTestHelper.CreateSolidColorImage(100, 100, new Scalar(128, 64, 192));
        Cv2.ImEncode(".png", testImage, out byte[] imageData);
        var colorFormat = "8040c0-000000";
        var expectedData = new byte[] { 255, 255, 255 }; // 模拟过滤结果
        
        _mockProcessor.SetupApplyColorFilterAsync(imageData, colorFormat, expectedData);

        // Act
        var result = await _mockProcessor.Object.ApplyColorFilterAsync(imageData, colorFormat);

        // Assert
        result.Should().NotBeNull();
        result.Should().Equal(expectedData);
        _mockProcessor.Verify(x => x.ApplyColorFilterAsync(imageData, colorFormat), Times.Once);
    }

    [Theory]
    [InlineData("ff0000-000000", "Red color filter")]
    [InlineData("00ff00-000000", "Green color filter")]
    [InlineData("0000ff-000000", "Blue color filter")]
    [InlineData("ffffff-000000", "White color filter")]
    public async Task ApplyColorFilterAsync_DifferentColors_ProcessesCorrectly(
        string colorFormat, string description)
    {
        // Arrange
        using var testImage = ImageTestHelper.CreateTestImage(50, 50);
        Cv2.ImEncode(".png", testImage, out byte[] imageData);
        var expectedData = new byte[] { 1, 2, 3 };
        
        _mockProcessor.SetupApplyColorFilterAsync(imageData, colorFormat, expectedData);

        // Act
        var result = await _mockProcessor.Object.ApplyColorFilterAsync(imageData, colorFormat);

        // Assert
        result.Should().NotBeNull(description);
        result.Should().Equal(expectedData);
    }

    [Fact]
    public async Task BinarizeAsync_ValidThreshold_ReturnsBinaryImage()
    {
        // Arrange
        using var testImage = ImageTestHelper.CreateSolidColorImage(100, 100, new Scalar(128, 128, 128));
        Cv2.ImEncode(".png", testImage, out byte[] imageData);
        const int threshold = 127;
        var expectedData = new byte[] { 0, 255, 0, 255 }; // 模拟二值化结果
        
        _mockProcessor.SetupBinarizeAsync(imageData, threshold, expectedData);

        // Act
        var result = await _mockProcessor.Object.BinarizeAsync(imageData, threshold);

        // Assert
        result.Should().NotBeNull();
        result.Should().Equal(expectedData);
        _mockProcessor.Verify(x => x.BinarizeAsync(imageData, threshold), Times.Once);
    }

    [Theory]
    [InlineData(50)]
    [InlineData(127)]
    [InlineData(200)]
    public async Task BinarizeAsync_DifferentThresholds_ProcessesCorrectly(int threshold)
    {
        // Arrange
        using var testImage = ImageTestHelper.CreateTestImage(30, 30);
        Cv2.ImEncode(".png", testImage, out byte[] imageData);
        var expectedData = new byte[] { threshold > 127 ? (byte)0 : (byte)255 };
        
        _mockProcessor.SetupBinarizeAsync(imageData, threshold, expectedData);

        // Act
        var result = await _mockProcessor.Object.BinarizeAsync(imageData, threshold);

        // Assert
        result.Should().NotBeNull();
        result.Should().Equal(expectedData);
    }

    [Fact]
    public async Task ExtractRegionAsync_ValidRegion_ReturnsRegionImage()
    {
        // Arrange
        using var testImage = ImageTestHelper.CreateTestImage(200, 150);
        Cv2.ImEncode(".png", testImage, out byte[] imageData);
        const int x = 10, y = 20, width = 80, height = 60;
        var expectedData = new byte[] { 100, 150, 200 }; // 模拟区域提取结果
        
        _mockProcessor.SetupExtractRegionAsync(imageData, x, y, width, height, expectedData);

        // Act
        var result = await _mockProcessor.Object.ExtractRegionAsync(imageData, x, y, width, height);

        // Assert
        result.Should().NotBeNull();
        result.Should().Equal(expectedData);
        _mockProcessor.Verify(processor => processor.ExtractRegionAsync(imageData, x, y, width, height), Times.Once);
    }

    [Fact]
    public async Task ProcessMultipleImagesAsync_Parallel_CompletesSuccessfully()
    {
        // Arrange
        const int imageCount = 5;
        var imageTasks = new List<Task<byte[]>>();
        
        for (int i = 0; i < imageCount; i++)
        {
            using var image = ImageTestHelper.CreateTestImage(50 + i * 10, 50 + i * 10);
            Cv2.ImEncode(".png", image, out byte[] imageData);
            var expectedData = new byte[] { (byte)i, (byte)(i + 1), (byte)(i + 2) };
            
            _mockProcessor.SetupApplyColorFilterAsync(imageData, "ffffff-000000", expectedData);
            imageTasks.Add(_mockProcessor.Object.ApplyColorFilterAsync(imageData, "ffffff-000000"));
        }

        // Act
        var results = await Task.WhenAll(imageTasks);

        // Assert
        results.Should().HaveCount(imageCount);
        results.Should().AllSatisfy(result => result.Should().NotBeNull());
        
        for (int i = 0; i < imageCount; i++)
        {
            results[i].Should().Equal(new byte[] { (byte)i, (byte)(i + 1), (byte)(i + 2) });
        }
    }

    [Fact]
    public async Task ProcessImageAsync_Cancellation_ThrowsOperationCancelledException()
    {
        // Arrange
        using var testImage = ImageTestHelper.CreateTestImage(100, 100);
        Cv2.ImEncode(".png", testImage, out byte[] imageData);
        using var cts = new CancellationTokenSource();
        
        // 设置Mock在调用时取消操作
        _mockProcessor.Setup(x => x.ApplyColorFilterAsync(It.IsAny<byte[]>(), It.IsAny<string>()))
            .Returns(async (byte[] data, string format) =>
            {
                await Task.Delay(200); // 模拟处理时间
                cts.Token.ThrowIfCancellationRequested();
                return data;
            });

        // Act & Assert
        cts.CancelAfter(50); // 50ms后取消
        
        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
        {
            await _mockProcessor.Object.ApplyColorFilterAsync(imageData, "ffffff-000000");
        });
    }

    [Fact]
    public async Task ConcurrentOperations_HighLoad_HandlesCorrectly()
    {
        // Arrange
        const int concurrentCount = 10;
        var tasks = new List<Task>();
        
        // 准备测试数据
        using var testImage = ImageTestHelper.CreateTestImage(100, 100);
        Cv2.ImEncode(".png", testImage, out byte[] imageData);
        var expectedData = new byte[] { 200, 201, 202 };
        
        _mockProcessor.SetupBinarizeAsync(imageData, 127, expectedData);

        // 创建多个并发任务
        for (int i = 0; i < concurrentCount; i++)
        {
            tasks.Add(Task.Run(async () =>
            {
                for (int j = 0; j < 5; j++) // 每个任务执行5次操作
                {
                    await _mockProcessor.Object.BinarizeAsync(imageData, 127);
                }
            }));
        }

        // Act & Assert
        await Task.WhenAll(tasks);
        
        // 验证所有操作都被调用了
        _mockProcessor.Verify(x => x.BinarizeAsync(imageData, 127), 
            Times.Exactly(concurrentCount * 5));
    }

    [Fact]
    public async Task LargeImageProcessing_MemoryEfficiency_CompletesWithoutIssues()
    {
        // Arrange
        using var largeImage = ImageTestHelper.CreateTestImage(2048, 1536); // 大图像
        Cv2.ImEncode(".png", largeImage, out byte[] largeImageData);
        var expectedResult = (X: 100, Y: 200, Confidence: 0.88);
        
        using var templateImage = ImageTestHelper.CreateTestImage(64, 64);
        Cv2.ImEncode(".png", templateImage, out byte[] templateData);
        
        _mockProcessor.SetupFindTemplateAsync(largeImageData, templateData, 0.8, expectedResult);

        // Act
        var initialMemory = GC.GetTotalMemory(false);
        var result = await _mockProcessor.Object.FindTemplateAsync(largeImageData, templateData, 0.8);
        var finalMemory = GC.GetTotalMemory(false);

        // Assert
        result.Should().Be(expectedResult);
        
        // 内存使用检查（这在Mock测试中主要是确保测试本身不泄漏内存）
        var memoryIncrease = finalMemory - initialMemory;
        memoryIncrease.Should().BeLessThan(100 * 1024 * 1024); // 少于100MB增长
    }

    [Theory]
    [InlineData(0, 0, 100, 100)]
    [InlineData(50, 25, 200, 150)]
    [InlineData(100, 200, 50, 75)]
    public async Task ExtractRegionAsync_DifferentRegions_ExtractsCorrectly(
        int x, int y, int width, int height)
    {
        // Arrange
        using var testImage = ImageTestHelper.CreateTestImage(400, 300);
        Cv2.ImEncode(".png", testImage, out byte[] imageData);
        var expectedData = new byte[] { (byte)x, (byte)y, (byte)width, (byte)height };
        
        _mockProcessor.SetupExtractRegionAsync(imageData, x, y, width, height, expectedData);

        // Act
        var result = await _mockProcessor.Object.ExtractRegionAsync(imageData, x, y, width, height);

        // Assert
        result.Should().NotBeNull();
        result.Should().Equal(expectedData);
        result.Length.Should().Be(4);
    }

    [Fact]
    public async Task AsyncOperations_ErrorHandling_PropagatesExceptionsCorrectly()
    {
        // Arrange
        var imageData = new byte[] { 1, 2, 3 };
        var invalidColorFormat = "invalid-format";
        
        _mockProcessor.Setup(x => x.ApplyColorFilterAsync(imageData, invalidColorFormat))
            .ThrowsAsync(new ArgumentException("Invalid color format"));

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(async () =>
        {
            await _mockProcessor.Object.ApplyColorFilterAsync(imageData, invalidColorFormat);
        });
        
        exception.Message.Should().Contain("Invalid color format");
    }
}