using OpenCvSharp;

namespace Zsr.Tuse.Core.Interfaces;

/// <summary>
/// 图像处理服务接口
/// </summary>
public interface IImageProcessor
{
    /// <summary>
    /// 转换为灰度图
    /// </summary>
    /// <param name="image">源图像</param>
    /// <returns>灰度图像</returns>
    Mat ConvertToGrayscale(Mat image);

    /// <summary>
    /// 根据颜色二值化
    /// </summary>
    /// <param name="image">源图像</param>
    /// <param name="colorFormat">颜色格式 (如: "e6c89b-000000")</param>
    /// <returns>二值化后的图像</returns>
    Mat BinarizeByColor(Mat image, string colorFormat);

    /// <summary>
    /// Canny边缘检测
    /// </summary>
    /// <param name="image">源图像（灰度）</param>
    /// <param name="threshold1">第一个阈值</param>
    /// <param name="threshold2">第二个阈值</param>
    /// <returns>边缘图像</returns>
    Mat ApplyCannyEdgeDetection(Mat image, double threshold1, double threshold2);

    /// <summary>
    /// 分割字符
    /// </summary>
    /// <param name="image">源图像</param>
    /// <returns>分割的字符图像数组</returns>
    Mat[] SplitCharacters(Mat image);

    /// <summary>
    /// 模板匹配查找
    /// </summary>
    /// <param name="sourceImage">源图像字节数组</param>
    /// <param name="templateImage">模板图像字节数组</param>
    /// <param name="threshold">相似度阈值</param>
    /// <returns>匹配结果(X坐标, Y坐标, 置信度)</returns>
    Task<(int X, int Y, double Confidence)> FindTemplateAsync(byte[] sourceImage, byte[] templateImage, double threshold);

    /// <summary>
    /// 颜色过滤
    /// </summary>
    /// <param name="imageData">图像字节数组</param>
    /// <param name="colorFormat">颜色格式 (如: "e6c89b-000000")</param>
    /// <returns>过滤后的图像字节数组</returns>
    Task<byte[]> ApplyColorFilterAsync(byte[] imageData, string colorFormat);

    /// <summary>
    /// 图像二值化
    /// </summary>
    /// <param name="imageData">图像字节数组</param>
    /// <param name="threshold">二值化阈值</param>
    /// <returns>二值化后的图像字节数组</returns>
    Task<byte[]> BinarizeAsync(byte[] imageData, int threshold = 127);

    /// <summary>
    /// 提取图像区域
    /// </summary>
    /// <param name="imageData">源图像字节数组</param>
    /// <param name="x">起始X坐标</param>
    /// <param name="y">起始Y坐标</param>
    /// <param name="width">宽度</param>
    /// <param name="height">高度</param>
    /// <returns>区域图像字节数组</returns>
    Task<byte[]> ExtractRegionAsync(byte[] imageData, int x, int y, int width, int height);
}