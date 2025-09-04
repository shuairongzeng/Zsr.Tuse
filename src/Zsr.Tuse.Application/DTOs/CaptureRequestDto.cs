namespace Zsr.Tuse.Application.DTOs;

/// <summary>
/// 屏幕截图请求DTO
/// </summary>
public class CaptureRequestDto
{
    /// <summary>
    /// 截图模式
    /// </summary>
    public string Mode { get; set; } = "FullScreen";

    /// <summary>
    /// 显示器索引
    /// </summary>
    public int DisplayIndex { get; set; } = 0;

    /// <summary>
    /// 延迟秒数
    /// </summary>
    public int DelaySeconds { get; set; } = 0;

    /// <summary>
    /// 截图区域X坐标（区域模式使用）
    /// </summary>
    public int X { get; set; } = 0;

    /// <summary>
    /// 截图区域Y坐标（区域模式使用）
    /// </summary>
    public int Y { get; set; } = 0;

    /// <summary>
    /// 截图区域宽度（区域模式使用）
    /// </summary>
    public int Width { get; set; } = 800;

    /// <summary>
    /// 截图区域高度（区域模式使用）
    /// </summary>
    public int Height { get; set; } = 600;

    /// <summary>
    /// 输出格式
    /// </summary>
    public string OutputFormat { get; set; } = "PNG";

    /// <summary>
    /// 输出路径
    /// </summary>
    public string? OutputPath { get; set; }
}