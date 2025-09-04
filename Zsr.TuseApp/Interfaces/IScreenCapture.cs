using OpenCvSharp;

namespace Zsr.TuseApp.Interfaces
{
    /// <summary>
    /// 屏幕截图接口
    /// 负责截取屏幕指定区域的图像
    /// </summary>
    public interface IScreenCapture
    {
        /// <summary>
        /// 截取屏幕指定区域
        /// </summary>
        /// <param name="region">要截取的区域</param>
        /// <returns>截取的图像，失败时返回null</returns>
        Mat CaptureRegion(Rect region);
    }
}