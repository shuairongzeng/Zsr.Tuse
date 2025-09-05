using System.Drawing;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using Zsr.Tuse.Core.Interfaces;

namespace Zsr.Tuse.Infrastructure.ScreenCapture;

/// <summary>
/// Windows屏幕截图服务实现
/// </summary>
public class WindowsScreenCaptureService : IScreenCapture
{
    public Mat CaptureRegion(Rect region)
    {
        return CaptureRegion(region.X, region.Y, region.Width, region.Height);
    }

    public Mat CaptureRegion(int x, int y, int width, int height)
    {
        // 参数验证
        if (x < 0) throw new ArgumentException("X坐标不能为负数", nameof(x));
        if (y < 0) throw new ArgumentException("Y坐标不能为负数", nameof(y));
        if (width <= 0) throw new ArgumentException("宽度必须大于0", nameof(width));
        if (height <= 0) throw new ArgumentException("高度必须大于0", nameof(height));

        using var bitmap = new Bitmap(width, height);
        using var graphics = Graphics.FromImage(bitmap);
        
        // 截取指定区域的屏幕
        graphics.CopyFromScreen(x, y, 0, 0, new System.Drawing.Size(width, height));
        
        // 转换为OpenCV Mat格式并确保为3通道BGR格式
        var mat = BitmapConverter.ToMat(bitmap);
        
        // 如果是4通道RGBA，转换为3通道BGR
        if (mat.Type() == MatType.CV_8UC4)
        {
            var bgrMat = new Mat();
            Cv2.CvtColor(mat, bgrMat, ColorConversionCodes.RGBA2BGR);
            mat.Dispose();
            return bgrMat;
        }
        
        return mat;
    }

    public Mat CaptureFullScreen()
    {
        // 获取主屏幕尺寸
        var primaryScreen = System.Windows.Forms.Screen.PrimaryScreen;
        if (primaryScreen == null)
        {
            throw new InvalidOperationException("无法获取主屏幕信息");
        }
        
        var bounds = primaryScreen.Bounds;
        return CaptureRegion(0, 0, bounds.Width, bounds.Height);
    }

    public Mat[] CaptureMultipleDisplays()
    {
        var screens = System.Windows.Forms.Screen.AllScreens;
        var captures = new List<Mat>();

        foreach (var screen in screens)
        {
            var bounds = screen.Bounds;
            var capture = CaptureRegion(bounds.X, bounds.Y, bounds.Width, bounds.Height);
            captures.Add(capture);
        }

        return captures.ToArray();
    }
}