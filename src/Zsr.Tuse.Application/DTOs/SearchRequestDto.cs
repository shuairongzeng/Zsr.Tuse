namespace Zsr.Tuse.Application.DTOs;

/// <summary>
/// 文本搜索请求数据传输对象
/// </summary>
public class SearchRequestDto
{
    /// <summary>
    /// 搜索区域起始X坐标
    /// </summary>
    public int X { get; set; }

    /// <summary>
    /// 搜索区域起始Y坐标
    /// </summary>
    public int Y { get; set; }

    /// <summary>
    /// 搜索区域宽度
    /// </summary>
    public int Width { get; set; }

    /// <summary>
    /// 搜索区域高度
    /// </summary>
    public int Height { get; set; }

    /// <summary>
    /// 要搜索的文本（支持用|分隔的多个选项）
    /// </summary>
    public string Text { get; set; } = string.Empty;

    /// <summary>
    /// 颜色格式 (如: "e6c89b-000000")
    /// </summary>
    public string ColorFormat { get; set; } = string.Empty;

    /// <summary>
    /// 相似度阈值 (0.0 - 1.0)
    /// </summary>
    public double Similarity { get; set; } = 0.9;

    /// <summary>
    /// 字库文件路径
    /// </summary>
    public string? FontPath { get; set; }
}