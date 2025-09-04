using Zsr.Tuse.Core.Exceptions;

namespace Zsr.Tuse.Core.Results;

/// <summary>
/// 操作结果包装器
/// </summary>
public class OperationResult
{
    /// <summary>
    /// 操作是否成功
    /// </summary>
    public bool IsSuccess { get; }
    
    /// <summary>
    /// 错误信息
    /// </summary>
    public string? ErrorMessage { get; }
    
    /// <summary>
    /// 用户友好的错误消息
    /// </summary>
    public string? UserErrorMessage { get; }
    
    /// <summary>
    /// 错误代码
    /// </summary>
    public string? ErrorCode { get; }
    
    /// <summary>
    /// 异常详情
    /// </summary>
    public object? ErrorDetails { get; }

    protected OperationResult(bool isSuccess, string? errorMessage = null, string? userErrorMessage = null, string? errorCode = null, object? errorDetails = null)
    {
        IsSuccess = isSuccess;
        ErrorMessage = errorMessage;
        UserErrorMessage = userErrorMessage;
        ErrorCode = errorCode;
        ErrorDetails = errorDetails;
    }

    /// <summary>
    /// 创建成功结果
    /// </summary>
    public static OperationResult Success() => new(true);

    /// <summary>
    /// 创建失败结果
    /// </summary>
    public static OperationResult Failure(string errorMessage, string? userErrorMessage = null, string? errorCode = null, object? errorDetails = null)
        => new(false, errorMessage, userErrorMessage, errorCode, errorDetails);

    /// <summary>
    /// 从异常创建失败结果
    /// </summary>
    public static OperationResult FromException(Exception exception)
    {
        return exception switch
        {
            ZsrTuseException zsrException => new(
                false, 
                zsrException.Message, 
                zsrException.UserMessage, 
                zsrException.ErrorCode, 
                zsrException.Details),
            _ => new(false, exception.Message, "操作失败", "UNKNOWN_ERROR", null)
        };
    }
}

/// <summary>
/// 带返回值的操作结果
/// </summary>
public class OperationResult<T> : OperationResult
{
    /// <summary>
    /// 操作结果数据
    /// </summary>
    public T? Data { get; }

    private OperationResult(bool isSuccess, T? data = default, string? errorMessage = null, string? userErrorMessage = null, string? errorCode = null, object? errorDetails = null)
        : base(isSuccess, errorMessage, userErrorMessage, errorCode, errorDetails)
    {
        Data = data;
    }

    /// <summary>
    /// 创建成功结果
    /// </summary>
    public static OperationResult<T> Success(T data) => new(true, data);

    /// <summary>
    /// 创建失败结果
    /// </summary>
    public static OperationResult<T> Failure(string errorMessage, string? userErrorMessage = null, string? errorCode = null, object? errorDetails = null)
        => new(false, default, errorMessage, userErrorMessage, errorCode, errorDetails);

    /// <summary>
    /// 从异常创建失败结果
    /// </summary>
    public static OperationResult<T> FromException(Exception exception)
    {
        var baseResult = OperationResult.FromException(exception);
        return new(false, default, baseResult.ErrorMessage, baseResult.UserErrorMessage, baseResult.ErrorCode, baseResult.ErrorDetails);
    }

    /// <summary>
    /// 从基础结果创建泛型失败结果
    /// </summary>
    public static OperationResult<T> FromResult(OperationResult result)
    {
        if (result.IsSuccess)
            throw new ArgumentException("不能从成功的结果创建失败结果", nameof(result));
            
        return new(false, default, result.ErrorMessage, result.UserErrorMessage, result.ErrorCode, result.ErrorDetails);
    }
}