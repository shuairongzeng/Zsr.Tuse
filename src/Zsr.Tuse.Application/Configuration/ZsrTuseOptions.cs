namespace Zsr.Tuse.Application.Configuration;

/// <summary>
/// Zsr.Tuse配置选项
/// </summary>
public class ZsrTuseOptions
{
    /// <summary>
    /// 默认字库文件路径
    /// </summary>
    public string DefaultFontPath { get; set; } = "my_game_font.json";

    /// <summary>
    /// 默认相似度阈值
    /// </summary>
    public double DefaultSimilarity { get; set; } = 0.9;

    /// <summary>
    /// 默认颜色格式
    /// </summary>
    public string DefaultColorFormat { get; set; } = "e6c89b-000000";

    /// <summary>
    /// 是否启用日志
    /// </summary>
    public bool EnableLogging { get; set; } = true;

    /// <summary>
    /// 日志级别
    /// </summary>
    public string LogLevel { get; set; } = "Information";

    /// <summary>
    /// 默认搜索超时时间（毫秒）
    /// </summary>
    public int DefaultTimeoutMs { get; set; } = 5000;

    /// <summary>
    /// 是否启用性能监控
    /// </summary>
    public bool EnablePerformanceMonitoring { get; set; } = false;
}