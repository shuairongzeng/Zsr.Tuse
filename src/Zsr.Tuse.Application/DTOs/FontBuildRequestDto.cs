namespace Zsr.Tuse.Application.DTOs;

/// <summary>
/// 字库构建请求数据传输对象
/// </summary>
public class FontBuildRequestDto
{
    /// <summary>
    /// 字库图片文件路径
    /// </summary>
    public string ImagePath { get; set; } = string.Empty;

    /// <summary>
    /// 字符集字符串
    /// </summary>
    public string CharacterSet { get; set; } = string.Empty;

    /// <summary>
    /// 输出字库文件路径
    /// </summary>
    public string OutputPath { get; set; } = string.Empty;
}