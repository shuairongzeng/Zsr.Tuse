using OpenCvSharp;

namespace Zsr.Tuse.Core.Interfaces;

/// <summary>
/// 屏幕截图服务接口
/// </summary>
public interface IScreenCapture
{
    /// <summary>
    /// 截取指定区域的屏幕
    /// </summary>
    /// <param name="region">截图区域</param>
    /// <returns>截取的图像</returns>
    Mat CaptureRegion(Rect region);

    /// <summary>
    /// 截取指定区域的屏幕
    /// </summary>
    /// <param name="x">起始X坐标</param>
    /// <param name="y">起始Y坐标</param>
    /// <param name="width">宽度</param>
    /// <param name="height">高度</param>
    /// <returns>截取的图像</returns>
    Mat CaptureRegion(int x, int y, int width, int height);

    /// <summary>
    /// 截取全屏
    /// </summary>
    /// <returns>全屏图像</returns>
    Mat CaptureFullScreen();

    /// <summary>
    /// 截取多个显示器
    /// </summary>
    /// <returns>每个显示器的图像数组</returns>
    Mat[] CaptureMultipleDisplays();
}