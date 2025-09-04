namespace Zsr.Tuse.Core.Exceptions;

/// <summary>
/// Zsr.Tuse项目的基础异常类
/// </summary>
public abstract class ZsrTuseException : Exception
{
    /// <summary>
    /// 错误代码
    /// </summary>
    public string ErrorCode { get; }
    
    /// <summary>
    /// 用户友好的错误消息
    /// </summary>
    public string UserMessage { get; }
    
    /// <summary>
    /// 异常详情（用于日志记录）
    /// </summary>
    public object? Details { get; }

    protected ZsrTuseException(
        string errorCode, 
        string message, 
        string userMessage,
        object? details = null, 
        Exception? innerException = null)
        : base(message, innerException)
    {
        ErrorCode = errorCode ?? throw new ArgumentNullException(nameof(errorCode));
        UserMessage = userMessage ?? message;
        Details = details;
    }
}

/// <summary>
/// 字库相关异常
/// </summary>
public class FontException : ZsrTuseException
{
    public FontException(string message, string? userMessage = null, object? details = null, Exception? innerException = null)
        : base("FONT_ERROR", message, userMessage ?? "字库操作失败", details, innerException)
    {
    }
}

/// <summary>
/// 字库未找到异常
/// </summary>
public class FontNotFoundException : FontException
{
    public string FontPath { get; }

    public FontNotFoundException(string fontPath, Exception? innerException = null)
        : base(
            $"字库文件未找到: {fontPath}", 
            "指定的字库文件不存在，请检查文件路径", 
            new { FontPath = fontPath }, 
            innerException)
    {
        FontPath = fontPath;
    }
}

/// <summary>
/// 字符未找到异常
/// </summary>
public class CharacterNotFoundException : FontException
{
    public char Character { get; }

    public CharacterNotFoundException(char character, Exception? innerException = null)
        : base(
            $"字符未找到: '{character}'", 
            "当前字库中不包含此字符", 
            new { Character = character }, 
            innerException)
    {
        Character = character;
    }
}

/// <summary>
/// 文本搜索相关异常
/// </summary>
public class TextSearchException : ZsrTuseException
{
    public TextSearchException(string message, string? userMessage = null, object? details = null, Exception? innerException = null)
        : base("TEXT_SEARCH_ERROR", message, userMessage ?? "文本搜索失败", details, innerException)
    {
    }
}

/// <summary>
/// 图像处理相关异常
/// </summary>
public class ImageProcessingException : ZsrTuseException
{
    public ImageProcessingException(string message, string? userMessage = null, object? details = null, Exception? innerException = null)
        : base("IMAGE_PROCESSING_ERROR", message, userMessage ?? "图像处理失败", details, innerException)
    {
    }
}

/// <summary>
/// 屏幕截图相关异常
/// </summary>
public class ScreenCaptureException : ZsrTuseException
{
    public ScreenCaptureException(string message, string? userMessage = null, object? details = null, Exception? innerException = null)
        : base("SCREEN_CAPTURE_ERROR", message, userMessage ?? "屏幕截图失败", details, innerException)
    {
    }
}

/// <summary>
/// 配置相关异常
/// </summary>
public class ConfigurationException : ZsrTuseException
{
    public ConfigurationException(string message, string? userMessage = null, object? details = null, Exception? innerException = null)
        : base("CONFIGURATION_ERROR", message, userMessage ?? "配置错误", details, innerException)
    {
    }
}