using Moq;
using OpenCvSharp;
using Zsr.Tuse.Core.Interfaces;

namespace Zsr.Tuse.Tests.Helpers;

/// <summary>
/// Mock对象扩展方法，简化Mock使用
/// </summary>
public static class MockExtensions
{
    #region IScreenCapture Mock Extensions

    /// <summary>
    /// 设置CaptureRegion方法的Mock行为
    /// </summary>
    public static Mock<IScreenCapture> SetupCaptureRegion(this Mock<IScreenCapture> mock, 
        Rect region, Mat returnValue)
    {
        mock.Setup(x => x.CaptureRegion(region)).Returns(returnValue);
        return mock;
    }

    /// <summary>
    /// 设置CaptureRegion重载方法的Mock行为
    /// </summary>
    public static Mock<IScreenCapture> SetupCaptureRegion(this Mock<IScreenCapture> mock,
        int x, int y, int width, int height, Mat returnValue)
    {
        mock.Setup(sc => sc.CaptureRegion(x, y, width, height)).Returns(returnValue);
        return mock;
    }

    /// <summary>
    /// 设置CaptureFullScreen方法的Mock行为
    /// </summary>
    public static Mock<IScreenCapture> SetupCaptureFullScreen(this Mock<IScreenCapture> mock,
        Mat returnValue)
    {
        mock.Setup(x => x.CaptureFullScreen()).Returns(returnValue);
        return mock;
    }

    /// <summary>
    /// 设置CaptureMultipleDisplays方法的Mock行为
    /// </summary>
    public static Mock<IScreenCapture> SetupCaptureMultipleDisplays(this Mock<IScreenCapture> mock,
        Mat[] returnValue)
    {
        mock.Setup(x => x.CaptureMultipleDisplays()).Returns(returnValue);
        return mock;
    }

    #endregion

    #region IImageProcessor Mock Extensions

    /// <summary>
    /// 设置ConvertToGrayscale方法的Mock行为
    /// </summary>
    public static Mock<IImageProcessor> SetupConvertToGrayscale(this Mock<IImageProcessor> mock,
        Mat input, Mat returnValue)
    {
        mock.Setup(x => x.ConvertToGrayscale(input)).Returns(returnValue);
        return mock;
    }

    /// <summary>
    /// 设置BinarizeByColor方法的Mock行为
    /// </summary>
    public static Mock<IImageProcessor> SetupBinarizeByColor(this Mock<IImageProcessor> mock,
        Mat input, string colorFormat, Mat returnValue)
    {
        mock.Setup(x => x.BinarizeByColor(input, colorFormat)).Returns(returnValue);
        return mock;
    }

    /// <summary>
    /// 设置ApplyCannyEdgeDetection方法的Mock行为
    /// </summary>
    public static Mock<IImageProcessor> SetupApplyCannyEdgeDetection(this Mock<IImageProcessor> mock,
        Mat input, double threshold1, double threshold2, Mat returnValue)
    {
        mock.Setup(x => x.ApplyCannyEdgeDetection(input, threshold1, threshold2)).Returns(returnValue);
        return mock;
    }

    /// <summary>
    /// 设置SplitCharacters方法的Mock行为
    /// </summary>
    public static Mock<IImageProcessor> SetupSplitCharacters(this Mock<IImageProcessor> mock,
        Mat input, Mat[] returnValue)
    {
        mock.Setup(x => x.SplitCharacters(input)).Returns(returnValue);
        return mock;
    }

    /// <summary>
    /// 设置FindTemplateAsync方法的Mock行为
    /// </summary>
    public static Mock<IImageProcessor> SetupFindTemplateAsync(this Mock<IImageProcessor> mock,
        byte[] sourceImage, byte[] templateImage, double threshold, 
        (int X, int Y, double Confidence) returnValue)
    {
        mock.Setup(x => x.FindTemplateAsync(sourceImage, templateImage, threshold))
            .ReturnsAsync(returnValue);
        return mock;
    }

    /// <summary>
    /// 设置ApplyColorFilterAsync方法的Mock行为
    /// </summary>
    public static Mock<IImageProcessor> SetupApplyColorFilterAsync(this Mock<IImageProcessor> mock,
        byte[] imageData, string colorFormat, byte[] returnValue)
    {
        mock.Setup(x => x.ApplyColorFilterAsync(imageData, colorFormat))
            .ReturnsAsync(returnValue);
        return mock;
    }

    /// <summary>
    /// 设置BinarizeAsync方法的Mock行为
    /// </summary>
    public static Mock<IImageProcessor> SetupBinarizeAsync(this Mock<IImageProcessor> mock,
        byte[] imageData, int threshold, byte[] returnValue)
    {
        mock.Setup(x => x.BinarizeAsync(imageData, threshold))
            .ReturnsAsync(returnValue);
        return mock;
    }

    /// <summary>
    /// 设置ExtractRegionAsync方法的Mock行为
    /// </summary>
    public static Mock<IImageProcessor> SetupExtractRegionAsync(this Mock<IImageProcessor> mock,
        byte[] imageData, int x, int y, int width, int height, byte[] returnValue)
    {
        mock.Setup(ip => ip.ExtractRegionAsync(imageData, x, y, width, height))
            .ReturnsAsync(returnValue);
        return mock;
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// 创建具有基本设置的IScreenCapture Mock
    /// </summary>
    public static Mock<IScreenCapture> CreateScreenCaptureMock()
    {
        var mock = new Mock<IScreenCapture>();
        
        // 设置默认行为
        mock.Setup(x => x.CaptureFullScreen())
            .Returns(() => ImageTestHelper.CreateTestImage(1920, 1080));
        
        mock.Setup(x => x.CaptureRegion(It.IsAny<Rect>()))
            .Returns((Rect region) => ImageTestHelper.CreateTestImage(region.Width, region.Height));
        
        mock.Setup(x => x.CaptureRegion(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
            .Returns((int x, int y, int width, int height) => ImageTestHelper.CreateTestImage(width, height));
        
        return mock;
    }

    /// <summary>
    /// 创建具有基本设置的IImageProcessor Mock
    /// </summary>
    public static Mock<IImageProcessor> CreateImageProcessorMock()
    {
        var mock = new Mock<IImageProcessor>();
        
        // 设置默认行为
        mock.Setup(x => x.ConvertToGrayscale(It.IsAny<Mat>()))
            .Returns((Mat input) => ImageTestHelper.CreateSolidColorImage(input.Width, input.Height, Scalar.Gray));
        
        mock.Setup(x => x.BinarizeByColor(It.IsAny<Mat>(), It.IsAny<string>()))
            .Returns((Mat input, string format) => 
                ImageTestHelper.CreateSolidColorImage(input.Width, input.Height, Scalar.White));
        
        mock.Setup(x => x.ApplyCannyEdgeDetection(It.IsAny<Mat>(), It.IsAny<double>(), It.IsAny<double>()))
            .Returns((Mat input, double t1, double t2) => 
                ImageTestHelper.CreateSolidColorImage(input.Width, input.Height, Scalar.Black));
        
        // 异步方法默认设置
        mock.Setup(x => x.FindTemplateAsync(It.IsAny<byte[]>(), It.IsAny<byte[]>(), It.IsAny<double>()))
            .ReturnsAsync((10, 20, 0.95));
        
        mock.Setup(x => x.ApplyColorFilterAsync(It.IsAny<byte[]>(), It.IsAny<string>()))
            .ReturnsAsync((byte[] data, string format) => data);
        
        mock.Setup(x => x.BinarizeAsync(It.IsAny<byte[]>(), It.IsAny<int>()))
            .ReturnsAsync((byte[] data, int threshold) => data);
        
        mock.Setup(x => x.ExtractRegionAsync(It.IsAny<byte[]>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync((byte[] data, int x, int y, int w, int h) => data);
        
        return mock;
    }

    #endregion
}