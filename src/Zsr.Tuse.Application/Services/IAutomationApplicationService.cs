using Zsr.Tuse.Application.DTOs;

namespace Zsr.Tuse.Application.Services;

/// <summary>
/// 自动化应用服务接口
/// 提供高级业务流程协调功能
/// </summary>
public interface IAutomationApplicationService
{
    /// <summary>
    /// 在屏幕上搜索文本
    /// </summary>
    /// <param name="request">搜索请求</param>
    /// <returns>搜索结果</returns>
    Task<SearchResultDto> SearchTextAsync(SearchRequestDto request);

    /// <summary>
    /// 构建字库文件
    /// </summary>
    /// <param name="request">字库构建请求</param>
    /// <returns>构建结果</returns>
    Task<FontBuildResultDto> BuildFontLibraryAsync(FontBuildRequestDto request);

    /// <summary>
    /// 检查字库文件是否存在且有效
    /// </summary>
    /// <param name="fontPath">字库文件路径</param>
    /// <returns>是否有效</returns>
    Task<bool> ValidateFontLibraryAsync(string fontPath);

    /// <summary>
    /// 截取屏幕图像
    /// </summary>
    /// <param name="request">截图请求</param>
    /// <returns>截图结果（图像数据）</returns>
    Task<byte[]?> CaptureScreenAsync(CaptureRequestDto request);

    /// <summary>
    /// 获取系统状态信息
    /// </summary>
    /// <returns>系统状态信息</returns>
    Task<SystemStatusDto> GetSystemStatusAsync();
}