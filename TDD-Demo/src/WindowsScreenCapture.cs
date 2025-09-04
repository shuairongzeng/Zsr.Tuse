using OpenCvSharp;
using System.Drawing;
using System.Drawing.Imaging;

namespace Zsr.Tuse.TDD.Tests;

/// <summary>
/// TDD演示：第2轮 - Refactor阶段
/// 实现具体的屏幕截图服务
/// </summary>
public class WindowsScreenCapture : IScreenCapture
{
    public Mat CaptureRegion(Rect region)
    {
        try
        {
            using var bitmap = new Bitmap(region.Width, region.Height, PixelFormat.Format32bppArgb);
            using var graphics = Graphics.FromImage(bitmap);
            
            var drawingSize = new System.Drawing.Size(region.Width, region.Height);
            graphics.CopyFromScreen(region.X, region.Y, 0, 0, drawingSize, CopyPixelOperation.SourceCopy);
            
            // 转换为OpenCV Mat
            return OpenCvSharp.Extensions.BitmapConverter.ToMat(bitmap);
        }
        catch (Exception)
        {
            // 屏幕截图失败时返回null
            return null;
        }
    }
}

/// <summary>
/// TDD演示：图像处理服务实现
/// 支持颜色过滤和二值化
/// </summary>
public class ColorBasedImageProcessor : IImageProcessor
{
    public Mat ProcessImage(Mat image, string colorFormat)
    {
        if (image == null || string.IsNullOrEmpty(colorFormat))
        {
            return image;
        }

        try
        {
            // 解析颜色格式，例如："ffffff-000000"
            var parts = colorFormat.Split('-');
            if (parts.Length < 1)
            {
                return image;
            }

            var mainColorHex = parts[0];
            var mainColor = System.Drawing.ColorTranslator.FromHtml($"#{mainColorHex}");

            // 定义颜色的上下限，允许一定的容差
            int tolerance = 30;
            var lowerBound = new Scalar(
                Math.Max(0, mainColor.B - tolerance),
                Math.Max(0, mainColor.G - tolerance),
                Math.Max(0, mainColor.R - tolerance));
            var upperBound = new Scalar(
                Math.Min(255, mainColor.B + tolerance),
                Math.Min(255, mainColor.G + tolerance),
                Math.Min(255, mainColor.R + tolerance));

            // 创建颜色掩码
            var mask = new Mat();
            Cv2.InRange(image, lowerBound, upperBound, mask);
            return mask;
        }
        catch (Exception)
        {
            // 处理失败时返回原图
            return image;
        }
    }
}