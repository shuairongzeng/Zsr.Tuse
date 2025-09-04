using System.Drawing;

namespace Zsr.Tuse.UI.Services;

public interface IScreenService
{
    Color GetPixelColor(int x, int y);
    Point GetCursorPosition();
    Task<byte[]> CaptureScreenAsync();
    Task<byte[]> CaptureRegionAsync(int x, int y, int width, int height);
}