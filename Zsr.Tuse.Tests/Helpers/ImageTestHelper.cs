using OpenCvSharp;
using System.IO;
using Newtonsoft.Json;

namespace Zsr.Tuse.Tests.Helpers;

public static class ImageTestHelper
{
    public static Mat CreateSolidColorImage(int width, int height, Scalar color)
    {
        return new Mat(height, width, MatType.CV_8UC3, color);
    }

    public static Mat CreateTextImage(string text, int fontSize = 20)
    {
        var image = new Mat(100, 200, MatType.CV_8UC3, Scalar.White);
        Cv2.PutText(image, text, new OpenCvSharp.Point(10, 50), 
            HersheyFonts.HersheySimplex, 1, Scalar.Black, 2);
        return image;
    }

    public static bool ImagesAreEqual(Mat img1, Mat img2, double threshold = 0.01)
    {
        if (img1.Size() != img2.Size()) return false;
        
        using var diff = new Mat();
        Cv2.Absdiff(img1, img2, diff);
        var mean = Cv2.Mean(diff);
        return mean.Val0 < threshold;
    }

    public static void SaveTestImage(Mat image, string filename)
    {
        string testOutputDir = Path.Combine(Directory.GetCurrentDirectory(), "TestOutput");
        Directory.CreateDirectory(testOutputDir);
        string path = Path.Combine(testOutputDir, filename);
        Cv2.ImWrite(path, image);
    }

    public static Mat CreateTestImage(int width = 100, int height = 100)
    {
        return CreateSolidColorImage(width, height, new Scalar(128, 128, 128));
    }

    /// <summary>
    /// 创建用于测试的字符图像数据
    /// </summary>
    public static byte[] CreateTestCharacterData()
    {
        using var mat = new Mat(20, 20, MatType.CV_8UC1, new Scalar(255));
        Cv2.ImEncode(".png", mat, out byte[] data);
        return data;
    }

    /// <summary>
    /// 创建临时字库文件用于测试
    /// </summary>
    public static string CreateTestFontFile()
    {
        var fontData = new Dictionary<char, byte[]>
        {
            ['A'] = CreateTestCharacterData(),
            ['B'] = CreateTestCharacterData(),
            ['C'] = CreateTestCharacterData(),
            ['0'] = CreateTestCharacterData(),
            ['1'] = CreateTestCharacterData(),
            ['2'] = CreateTestCharacterData()
        };

        string json = JsonConvert.SerializeObject(fontData);
        string path = Path.GetTempFileName() + ".json";
        File.WriteAllText(path, json);
        return path;
    }

    /// <summary>
    /// 创建DPI缩放的测试图像
    /// </summary>
    public static Mat CreateDPIScaledTestImage(double scale)
    {
        int baseWidth = 200;
        int baseHeight = 100;
        int scaledWidth = (int)(baseWidth * scale);
        int scaledHeight = (int)(baseHeight * scale);
        
        var image = new Mat(scaledHeight, scaledWidth, MatType.CV_8UC1, Scalar.White);
        
        double fontSize = 0.8 * scale;
        int thickness = Math.Max(1, (int)(2 * scale));
        
        Cv2.PutText(image, "123", new OpenCvSharp.Point((int)(10 * scale), (int)(50 * scale)),
            HersheyFonts.HersheySimplex, fontSize, Scalar.Black, thickness);
        
        return image;
    }

    /// <summary>
    /// 旋转图像
    /// </summary>
    public static Mat RotateImage(Mat image, int angle)
    {
        var center = new Point2f(image.Width / 2f, image.Height / 2f);
        var rotationMatrix = Cv2.GetRotationMatrix2D(center, angle, 1.0);
        var result = new Mat();
        Cv2.WarpAffine(image, result, rotationMatrix, image.Size());
        return result;
    }

    /// <summary>
    /// 缩放图像
    /// </summary>
    public static Mat ScaleImage(Mat image, double scale)
    {
        var newSize = new OpenCvSharp.Size((int)(image.Width * scale), (int)(image.Height * scale));
        var result = new Mat();
        Cv2.Resize(image, result, newSize);
        return result;
    }

    /// <summary>
    /// 验证文件是否为有效的图像文件
    /// </summary>
    public static bool IsValidImageFile(string path)
    {
        if (!File.Exists(path)) return false;
        
        try
        {
            using var image = Cv2.ImRead(path);
            return !image.Empty();
        }
        catch
        {
            return false;
        }
    }
}