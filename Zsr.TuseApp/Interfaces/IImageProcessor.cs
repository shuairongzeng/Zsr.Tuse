using OpenCvSharp;

namespace Zsr.TuseApp.Interfaces
{
    /// <summary>
    /// 图像处理接口
    /// 用于颜色过滤、二值化等图像预处理操作
    /// </summary>
    public interface IImageProcessor
    {
        /// <summary>
        /// 处理图像（颜色过滤、二值化等）
        /// </summary>
        /// <param name="image">原始图像</param>
        /// <param name="colorFormat">颜色格式，如 "ffffff-000000"</param>
        /// <returns>处理后的图像</returns>
        Mat ProcessImage(Mat image, string colorFormat);
    }
}