namespace Zsr.Tuse.Application.DTOs;

/// <summary>
/// 文本搜索结果数据传输对象
/// </summary>
public class SearchResultDto
{
    /// <summary>
    /// 找到的文本位置X坐标
    /// </summary>
    public int X { get; set; }

    /// <summary>
    /// 找到的文本位置Y坐标
    /// </summary>
    public int Y { get; set; }

    /// <summary>
    /// 是否找到文本
    /// </summary>
    public bool IsFound { get; set; }

    /// <summary>
    /// 匹配置信度 (0.0 - 1.0)
    /// </summary>
    public double Confidence { get; set; }

    /// <summary>
    /// 实际匹配的文本内容
    /// </summary>
    public string MatchedText { get; set; } = string.Empty;

    /// <summary>
    /// 错误消息（如果有）
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// 创建表示未找到的搜索结果
    /// </summary>
    public static SearchResultDto NotFound => new()
    {
        X = -1,
        Y = -1,
        IsFound = false,
        Confidence = 0.0,
        MatchedText = string.Empty
    };

    /// <summary>
    /// 创建表示错误的搜索结果
    /// </summary>
    public static SearchResultDto Error(string errorMessage) => new()
    {
        X = -1,
        Y = -1,
        IsFound = false,
        Confidence = 0.0,
        MatchedText = string.Empty,
        ErrorMessage = errorMessage
    };
}