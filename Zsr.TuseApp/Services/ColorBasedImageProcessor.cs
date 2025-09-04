using OpenCvSharp;
using System.Drawing;
using Zsr.TuseApp.Interfaces;

namespace Zsr.TuseApp.Services
{
    /// <summary>
    /// 基于颜色的图像处理服务实现
    /// 支持颜色过滤和二值化处理，模拟大漠插件的颜色格式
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
                // 解析颜色格式，例如："e6c89b-000000"
                var parts = colorFormat.Split('-');
                if (parts.Length < 1)
                {
                    return image;
                }

                var mainColorHex = parts[0];
                var mainColor = ColorTranslator.FromHtml($"#{mainColorHex}");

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
}