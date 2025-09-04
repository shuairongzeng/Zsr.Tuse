namespace Zsr.Tuse.Application.DTOs;

/// <summary>
/// 系统状态数据传输对象
/// </summary>
public class SystemStatusDto
{
    /// <summary>
    /// 当前加载的字库路径
    /// </summary>
    public string? LoadedFontPath { get; set; }

    /// <summary>
    /// 字库是否已加载
    /// </summary>
    public bool IsFontLoaded { get; set; }

    /// <summary>
    /// 已加载字符数量
    /// </summary>
    public int CharacterCount { get; set; }

    /// <summary>
    /// 系统是否就绪
    /// </summary>
    public bool IsReady { get; set; }

    /// <summary>
    /// 版本信息
    /// </summary>
    public string Version { get; set; } = "1.0.0";

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdated { get; set; } = DateTime.Now;
}