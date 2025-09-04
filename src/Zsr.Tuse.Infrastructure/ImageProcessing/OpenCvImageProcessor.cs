using OpenCvSharp;
using Zsr.Tuse.Core.Interfaces;

namespace Zsr.Tuse.Infrastructure.ImageProcessing;

/// <summary>
/// OpenCV图像处理实现
/// </summary>
public class OpenCvImageProcessor : IImageProcessor, IDisposable
{
    private bool _disposed = false;

    /// <summary>
    /// 转换为灰度图
    /// </summary>
    public Mat ConvertToGrayscale(Mat image)
    {
        if (image == null) throw new ArgumentNullException(nameof(image));
        if (image.Empty()) throw new ArgumentException("Image cannot be empty", nameof(image));

        var result = new Mat();
        if (image.Type() == MatType.CV_8UC1)
        {
            // 已经是灰度图
            image.CopyTo(result);
        }
        else
        {
            Cv2.CvtColor(image, result, ColorConversionCodes.BGR2GRAY);
        }
        return result;
    }

    /// <summary>
    /// 根据颜色二值化
    /// </summary>
    public Mat BinarizeByColor(Mat image, string colorFormat)
    {
        if (image == null) throw new ArgumentNullException(nameof(image));
        if (string.IsNullOrEmpty(colorFormat)) throw new ArgumentNullException(nameof(colorFormat));
        if (image.Empty()) throw new ArgumentException("Image cannot be empty", nameof(image));

        // 解析颜色格式 "e6c89b-000000"
        var parts = colorFormat.Split('-');
        if (parts.Length != 2 || parts[0].Length != 6)
        {
            throw new ArgumentException("Invalid color format. Expected: 'rrggbb-tttttt'", nameof(colorFormat));
        }

        var targetColorHex = parts[0];
        
        // 将十六进制颜色转换为BGR
        var b = Convert.ToInt32(targetColorHex.Substring(4, 2), 16);
        var g = Convert.ToInt32(targetColorHex.Substring(2, 2), 16);
        var r = Convert.ToInt32(targetColorHex.Substring(0, 2), 16);
        var targetColor = new Scalar(b, g, r);

        // 创建颜色范围掩码
        var lowerBound = new Scalar(Math.Max(0, b - 30), Math.Max(0, g - 30), Math.Max(0, r - 30));
        var upperBound = new Scalar(Math.Min(255, b + 30), Math.Min(255, g + 30), Math.Min(255, r + 30));

        var mask = new Mat();
        Cv2.InRange(image, lowerBound, upperBound, mask);

        return mask;
    }

    /// <summary>
    /// Canny边缘检测
    /// </summary>
    public Mat ApplyCannyEdgeDetection(Mat image, double threshold1, double threshold2)
    {
        if (image == null) throw new ArgumentNullException(nameof(image));
        if (image.Empty()) throw new ArgumentException("Image cannot be empty", nameof(image));

        var result = new Mat();
        Cv2.Canny(image, result, threshold1, threshold2);
        return result;
    }

    /// <summary>
    /// 分割字符
    /// </summary>
    public Mat[] SplitCharacters(Mat image)
    {
        if (image == null) throw new ArgumentNullException(nameof(image));
        if (image.Empty()) return Array.Empty<Mat>();

        // 转换为灰度图
        using var gray = ConvertToGrayscale(image);
        
        // 二值化
        using var binary = new Mat();
        Cv2.Threshold(gray, binary, 127, 255, ThresholdTypes.Binary);

        // 寻找轮廓
        Cv2.FindContours(binary, out OpenCvSharp.Point[][] contours, out _, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

        var characters = new List<Mat>();
        
        foreach (var contour in contours)
        {
            var boundingRect = Cv2.BoundingRect(contour);
            
            // 过滤太小的区域
            if (boundingRect.Width < 5 || boundingRect.Height < 5)
                continue;

            var character = image[boundingRect].Clone();
            characters.Add(character);
        }

        return characters.ToArray();
    }

    /// <summary>
    /// 模板匹配查找
    /// </summary>
    public async Task<(int X, int Y, double Confidence)> FindTemplateAsync(
        byte[] sourceImage, byte[] templateImage, double threshold)
    {
        return await Task.Run(() =>
        {
            using var source = Cv2.ImDecode(sourceImage, ImreadModes.Color);
            using var template = Cv2.ImDecode(templateImage, ImreadModes.Color);
            using var result = new Mat();

            Cv2.MatchTemplate(source, template, result, TemplateMatchModes.CCoeffNormed);
            Cv2.MinMaxLoc(result, out _, out double maxVal, out _, out OpenCvSharp.Point maxLoc);

            if (maxVal >= threshold)
            {
                return (maxLoc.X, maxLoc.Y, maxVal);
            }

            return (-1, -1, maxVal);
        });
    }

    /// <summary>
    /// 颜色过滤
    /// </summary>
    public async Task<byte[]> ApplyColorFilterAsync(byte[] imageData, string colorFormat)
    {
        return await Task.Run(() =>
        {
            using var image = Cv2.ImDecode(imageData, ImreadModes.Color);
            using var filtered = BinarizeByColor(image, colorFormat);
            return filtered.ToBytes(".png");
        });
    }

    /// <summary>
    /// 图像二值化
    /// </summary>
    public async Task<byte[]> BinarizeAsync(byte[] imageData, int threshold = 127)
    {
        return await Task.Run(() =>
        {
            using var image = Cv2.ImDecode(imageData, ImreadModes.Color);
            using var gray = ConvertToGrayscale(image);
            
            using var binary = new Mat();
            Cv2.Threshold(gray, binary, threshold, 255, ThresholdTypes.Binary);

            return binary.ToBytes(".png");
        });
    }

    /// <summary>
    /// 提取图像区域
    /// </summary>
    public async Task<byte[]> ExtractRegionAsync(byte[] imageData, int x, int y, int width, int height)
    {
        return await Task.Run(() =>
        {
            using var image = Cv2.ImDecode(imageData, ImreadModes.Color);
            var rect = new Rect(x, y, width, height);
            using var region = image[rect];

            return region.ToBytes(".png");
        });
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            // OpenCV资源通过using自动释放
            _disposed = true;
        }
    }
}