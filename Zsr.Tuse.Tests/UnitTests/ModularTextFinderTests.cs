using Xunit;
using FluentAssertions;
using Moq;
using OpenCvSharp;
using Zsr.TuseApp.Interfaces;
using Zsr.TuseApp.Models;
using Zsr.TuseApp.Services;

namespace Zsr.Tuse.Tests.UnitTests
{
    /// <summary>
    /// 模块化TextFinder的单元测试
    /// 基于TDD方法论，验证依赖注入和接口交互
    /// </summary>
    public class ModularTextFinderTests
    {
        private readonly Mock<IScreenCapture> _mockScreenCapture;
        private readonly Mock<IImageProcessor> _mockImageProcessor;
        private readonly Mock<ITemplateMatching> _mockTemplateMatching;
        private readonly ModularTextFinder _textFinder;

        public ModularTextFinderTests()
        {
            _mockScreenCapture = new Mock<IScreenCapture>();
            _mockImageProcessor = new Mock<IImageProcessor>();
            _mockTemplateMatching = new Mock<ITemplateMatching>();
            _textFinder = new ModularTextFinder(
                _mockScreenCapture.Object, 
                _mockImageProcessor.Object, 
                _mockTemplateMatching.Object);
        }

        [Fact]
        public void FindText_ValidInput_ShouldReturnExpectedResult()
        {
            // Arrange
            var searchRegion = new Rect(0, 0, 100, 50);
            var textToFind = "Hello";
            var colorFormat = "ffffff-000000";
            var similarity = 0.8;

            var testImage = CreateTestImage();
            var processedImage = CreateBinaryImage();

            _mockScreenCapture
                .Setup(sc => sc.CaptureRegion(searchRegion))
                .Returns(testImage);

            _mockImageProcessor
                .Setup(ip => ip.ProcessImage(testImage, colorFormat))
                .Returns(processedImage);

            _mockTemplateMatching
                .Setup(tm => tm.FindText(processedImage, textToFind, similarity))
                .Returns(TemplateMatchResult.Found(new Point(10, 20), textToFind, 0.95));

            // Act
            var result = _textFinder.FindText(searchRegion, textToFind, colorFormat, similarity);

            // Assert
            result.Should().NotBeNull();
            result.IsFound.Should().BeTrue();
            result.Position.Should().Be(new Point(10, 20)); // 绝对位置 = 相对位置 + 区域偏移
            result.MatchedText.Should().Be(textToFind);
            result.Confidence.Should().Be(0.95);

            // 验证所有依赖都被正确调用
            _mockScreenCapture.Verify(sc => sc.CaptureRegion(searchRegion), Times.Once);
            _mockImageProcessor.Verify(ip => ip.ProcessImage(testImage, colorFormat), Times.Once);
            _mockTemplateMatching.Verify(tm => tm.FindText(processedImage, textToFind, similarity), Times.Once);
        }

        [Fact]
        public void FindText_MultipleOptions_ShouldFindFirstMatch()
        {
            // Arrange
            var searchRegion = new Rect(0, 0, 200, 100);
            var multipleOptions = "Option1|Option2|Option3";
            
            var testImage = CreateTestImage();
            var processedImage = CreateBinaryImage();

            _mockScreenCapture.Setup(sc => sc.CaptureRegion(It.IsAny<Rect>())).Returns(testImage);
            _mockImageProcessor.Setup(ip => ip.ProcessImage(It.IsAny<Mat>(), It.IsAny<string>())).Returns(processedImage);

            // 模拟第一个选项找不到，第二个选项找到
            _mockTemplateMatching
                .Setup(tm => tm.FindText(It.IsAny<Mat>(), "Option1", It.IsAny<double>()))
                .Returns(TemplateMatchResult.NotFound);
                
            _mockTemplateMatching
                .Setup(tm => tm.FindText(It.IsAny<Mat>(), "Option2", It.IsAny<double>()))
                .Returns(TemplateMatchResult.Found(new Point(50, 30), "Option2", 0.9));

            // Act
            var result = _textFinder.FindText(searchRegion, multipleOptions, "ffffff-000000", 0.8);

            // Assert
            result.IsFound.Should().BeTrue();
            result.MatchedText.Should().Be("Option2");
            result.Position.Should().Be(new Point(50, 30));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("   ")]
        public void FindText_InvalidInput_ShouldReturnNotFound(string invalidText)
        {
            // Act
            var result = _textFinder.FindText(new Rect(0, 0, 100, 50), invalidText, "ffffff-000000", 0.8);

            // Assert
            result.Should().NotBeNull();
            result.IsFound.Should().BeFalse();
            result.Position.Should().Be(new Point(-1, -1));

            // 验证没有调用任何依赖服务
            _mockScreenCapture.Verify(sc => sc.CaptureRegion(It.IsAny<Rect>()), Times.Never);
        }

        [Fact]
        public void FindText_ScreenCaptureFails_ShouldReturnNotFound()
        {
            // Arrange
            _mockScreenCapture
                .Setup(sc => sc.CaptureRegion(It.IsAny<Rect>()))
                .Returns((Mat)null);

            // Act
            var result = _textFinder.FindText(new Rect(0, 0, 100, 50), "Hello", "ffffff-000000", 0.8);

            // Assert
            result.Should().NotBeNull();
            result.IsFound.Should().BeFalse();
        }

        [Fact]
        public void FindText_ImageProcessingFails_ShouldReturnNotFound()
        {
            // Arrange
            var testImage = CreateTestImage();
            _mockScreenCapture.Setup(sc => sc.CaptureRegion(It.IsAny<Rect>())).Returns(testImage);
            _mockImageProcessor.Setup(ip => ip.ProcessImage(It.IsAny<Mat>(), It.IsAny<string>())).Returns((Mat)null);

            // Act
            var result = _textFinder.FindText(new Rect(0, 0, 100, 50), "Hello", "ffffff-000000", 0.8);

            // Assert
            result.IsFound.Should().BeFalse();
        }

        private Mat CreateTestImage()
        {
            return new Mat(50, 100, MatType.CV_8UC3, new Scalar(255, 255, 255));
        }

        private Mat CreateBinaryImage()
        {
            return new Mat(50, 100, MatType.CV_8UC1, new Scalar(255));
        }
    }
}