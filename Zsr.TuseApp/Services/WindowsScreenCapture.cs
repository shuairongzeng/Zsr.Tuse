using OpenCvSharp;
using System.Drawing;
using System.Drawing.Imaging;
using Zsr.TuseApp.Interfaces;

namespace Zsr.TuseApp.Services
{
    /// <summary>
    /// Windows系统屏幕截图服务实现
    /// 基于System.Drawing的Graphics.CopyFromScreen方法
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
}