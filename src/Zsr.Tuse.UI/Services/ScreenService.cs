using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Zsr.Tuse.UI.Services;

public class ScreenService : IScreenService
{
    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out POINT lpPoint);

    [DllImport("gdi32.dll")]
    private static extern uint GetPixel(IntPtr hdc, int nXPos, int nYPos);

    [DllImport("user32.dll")]
    private static extern IntPtr GetDC(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    public Color GetPixelColor(int x, int y)
    {
        IntPtr hdc = GetDC(IntPtr.Zero);
        try
        {
            uint pixel = GetPixel(hdc, x, y);
            Color color = Color.FromArgb(
                (int)(pixel & 0x000000FF),         // Red
                (int)((pixel & 0x0000FF00) >> 8),  // Green
                (int)((pixel & 0x00FF0000) >> 16)  // Blue
            );
            return color;
        }
        finally
        {
            ReleaseDC(IntPtr.Zero, hdc);
        }
    }

    public Point GetCursorPosition()
    {
        GetCursorPos(out POINT point);
        return new Point(point.X, point.Y);
    }

    public async Task<byte[]> CaptureScreenAsync()
    {
        return await Task.Run(() =>
        {
            var bounds = Screen.PrimaryScreen.Bounds;
            return CaptureRegion(bounds.X, bounds.Y, bounds.Width, bounds.Height);
        });
    }

    public async Task<byte[]> CaptureRegionAsync(int x, int y, int width, int height)
    {
        return await Task.Run(() => CaptureRegion(x, y, width, height));
    }

    private byte[] CaptureRegion(int x, int y, int width, int height)
    {
        using var bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
        using var graphics = Graphics.FromImage(bitmap);
        
        graphics.CopyFromScreen(x, y, 0, 0, new Size(width, height));
        
        using var stream = new System.IO.MemoryStream();
        bitmap.Save(stream, ImageFormat.Png);
        return stream.ToArray();
    }
}