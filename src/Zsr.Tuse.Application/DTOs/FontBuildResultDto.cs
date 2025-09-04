namespace Zsr.Tuse.Application.DTOs;

/// <summary>
/// 字库构建结果数据传输对象
/// </summary>
public class FontBuildResultDto
{
    /// <summary>
    /// 是否构建成功
    /// </summary>
    public bool IsSuccess { get; set; }

    /// <summary>
    /// 成功构建的字符数量
    /// </summary>
    public int CharacterCount { get; set; }

    /// <summary>
    /// 输出文件路径
    /// </summary>
    public string OutputPath { get; set; } = string.Empty;

    /// <summary>
    /// 错误消息（如果有）
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// 处理耗时（毫秒）
    /// </summary>
    public long ProcessingTimeMs { get; set; }

    /// <summary>
    /// 创建表示成功的字库构建结果
    /// </summary>
    public static FontBuildResultDto Success(int characterCount, string outputPath, long processingTimeMs) => new()
    {
        IsSuccess = true,
        CharacterCount = characterCount,
        OutputPath = outputPath,
        ProcessingTimeMs = processingTimeMs
    };

    /// <summary>
    /// 创建表示失败的字库构建结果
    /// </summary>
    public static FontBuildResultDto Failure(string errorMessage) => new()
    {
        IsSuccess = false,
        CharacterCount = 0,
        OutputPath = string.Empty,
        ErrorMessage = errorMessage,
        ProcessingTimeMs = 0
    };
}