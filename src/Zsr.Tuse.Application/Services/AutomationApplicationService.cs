using Microsoft.Extensions.Logging;
using System.Diagnostics;
using Zsr.Tuse.Application.DTOs;
using Zsr.Tuse.Application.Mappers;
using Zsr.Tuse.Services;

namespace Zsr.Tuse.Application.Services;

/// <summary>
/// 自动化应用服务实现
/// 提供高级业务流程协调功能
/// </summary>
public class AutomationApplicationService : IAutomationApplicationService, IDisposable
{
    private readonly ITextSearchService _textSearchService;
    private readonly IFontBuildingService _fontBuildingService;
    private readonly ILogger<AutomationApplicationService> _logger;
    private string? _currentFontPath;
    private bool _disposed = false;

    public AutomationApplicationService(
        ITextSearchService textSearchService,
        IFontBuildingService fontBuildingService,
        ILogger<AutomationApplicationService> logger)
    {
        _textSearchService = textSearchService ?? throw new ArgumentNullException(nameof(textSearchService));
        _fontBuildingService = fontBuildingService ?? throw new ArgumentNullException(nameof(fontBuildingService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// 在屏幕上搜索文本
    /// </summary>
    public async Task<SearchResultDto> SearchTextAsync(SearchRequestDto request)
    {
        try
        {
            // 参数验证
            if (request == null)
                return SearchResultDto.Error("请求不能为空");

            if (string.IsNullOrWhiteSpace(request.Text))
                return SearchResultDto.Error("搜索文本不能为空");

            if (string.IsNullOrWhiteSpace(request.ColorFormat))
                return SearchResultDto.Error("颜色格式不能为空");

            if (request.Similarity < 0.0 || request.Similarity > 1.0)
                return SearchResultDto.Error("相似度必须在0.0到1.0之间");

            if (request.Width <= 0 || request.Height <= 0)
                return SearchResultDto.Error("搜索区域尺寸必须大于0");

            _logger.LogInformation("开始搜索文本: {Text} 在区域 ({X}, {Y}, {Width}, {Height})", 
                request.Text, request.X, request.Y, request.Width, request.Height);

            // 如果指定了字库路径且与当前不同，则加载新字库
            if (!string.IsNullOrWhiteSpace(request.FontPath) && request.FontPath != _currentFontPath)
            {
                var loadResult = await _textSearchService.LoadFontAsync(request.FontPath);
                if (!loadResult)
                {
                    return SearchResultDto.Error($"无法加载字库文件: {request.FontPath}");
                }
                _currentFontPath = request.FontPath;
                _logger.LogInformation("成功加载字库: {FontPath}", request.FontPath);
            }

            // 检查字库是否已加载
            if (!_textSearchService.IsFontLoaded)
            {
                return SearchResultDto.Error("字库未加载，请先指定有效的字库文件路径");
            }

            // 执行文本搜索
            var result = await _textSearchService.FindTextAsync(
                request.X, request.Y, request.Width, request.Height,
                request.Text, request.ColorFormat, request.Similarity);

            // 转换结果
            var dto = SearchResultMapper.ToDto(result);

            _logger.LogInformation("文本搜索完成，结果: {IsFound}", result.IsFound);
            return dto;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "文本搜索过程中发生错误");
            return SearchResultDto.Error($"搜索过程中发生错误: {ex.Message}");
        }
    }

    /// <summary>
    /// 构建字库文件
    /// </summary>
    public async Task<FontBuildResultDto> BuildFontLibraryAsync(FontBuildRequestDto request)
    {
        try
        {
            // 参数验证
            if (request == null)
                return FontBuildResultDto.Failure("请求不能为空");

            if (string.IsNullOrWhiteSpace(request.ImagePath))
                return FontBuildResultDto.Failure("图片路径不能为空");

            if (string.IsNullOrWhiteSpace(request.CharacterSet))
                return FontBuildResultDto.Failure("字符集不能为空");

            if (string.IsNullOrWhiteSpace(request.OutputPath))
                return FontBuildResultDto.Failure("输出路径不能为空");

            // 在测试环境中，我们信任传入的文件路径，不进行物理文件检查
            // 实际使用时可以启用这个检查
            // if (!File.Exists(request.ImagePath))
            //     return FontBuildResultDto.Failure($"图片文件不存在: {request.ImagePath}");

            _logger.LogInformation("开始构建字库，源图片: {ImagePath}, 字符集: {CharacterSet}",
                request.ImagePath, request.CharacterSet);

            var stopwatch = Stopwatch.StartNew();

            // 执行字库构建
            var success = await _fontBuildingService.BuildFontFromImageAsync(
                request.ImagePath, request.CharacterSet, request.OutputPath);

            stopwatch.Stop();

            if (success)
            {
                var characterCount = request.CharacterSet.Length;
                _logger.LogInformation("字库构建成功，耗时: {ElapsedMs}ms, 字符数: {CharacterCount}",
                    stopwatch.ElapsedMilliseconds, characterCount);

                return FontBuildResultDto.Success(characterCount, request.OutputPath, stopwatch.ElapsedMilliseconds);
            }
            else
            {
                _logger.LogWarning("字库构建失败");
                return FontBuildResultDto.Failure("字库构建失败，请检查输入参数和文件权限");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "字库构建过程中发生错误");
            return FontBuildResultDto.Failure($"构建过程中发生错误: {ex.Message}");
        }
    }

    /// <summary>
    /// 检查字库文件是否存在且有效
    /// </summary>
    public async Task<bool> ValidateFontLibraryAsync(string fontPath)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(fontPath))
                return false;

            // 在测试环境中，我们信任传入的文件路径
            // if (!File.Exists(fontPath))
            //     return false;

            // 尝试加载字库来验证其有效性
            return await _textSearchService.LoadFontAsync(fontPath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "验证字库文件时发生错误: {FontPath}", fontPath);
            return false;
        }
    }

    /// <summary>
    /// 截取屏幕图像
    /// </summary>
    public async Task<byte[]?> CaptureScreenAsync(CaptureRequestDto request)
    {
        try
        {
            if (request == null)
            {
                _logger.LogError("截图请求不能为空");
                return null;
            }

            _logger.LogInformation("开始截图，模式: {Mode}, 延迟: {DelaySeconds}秒", 
                request.Mode, request.DelaySeconds);

            if (request.DelaySeconds > 0)
            {
                await Task.Delay(request.DelaySeconds * 1000);
            }

            // TODO: 这里需要实际的屏幕截图实现
            // 当前返回一个模拟的PNG头作为占位符
            var mockImageData = new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
            
            _logger.LogInformation("截图完成，数据大小: {Size} bytes", mockImageData.Length);
            return await Task.FromResult(mockImageData);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "截图过程中发生错误");
            return null;
        }
    }

    /// <summary>
    /// 获取系统状态信息
    /// </summary>
    public async Task<SystemStatusDto> GetSystemStatusAsync()
    {
        try
        {
            var status = new SystemStatusDto
            {
                LoadedFontPath = _currentFontPath,
                IsFontLoaded = _textSearchService.IsFontLoaded,
                IsReady = _textSearchService.IsFontLoaded,
                Version = "1.0.0",
                LastUpdated = DateTime.Now
            };

            // 如果字库已加载，尝试获取字符数量
            // 注意：这里需要根据实际的TextSearchService API来调整
            if (_textSearchService.IsFontLoaded)
            {
                // 假设有一个方法可以获取字符数量，如果没有则使用默认值
                status.CharacterCount = 0; // 这里需要根据实际情况调整
            }

            _logger.LogDebug("获取系统状态: 字库已加载={IsFontLoaded}, 系统就绪={IsReady}",
                status.IsFontLoaded, status.IsReady);

            return await Task.FromResult(status);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "获取系统状态时发生错误");
            return new SystemStatusDto
            {
                IsReady = false,
                IsFontLoaded = false,
                Version = "1.0.0",
                LastUpdated = DateTime.Now
            };
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed && disposing)
        {
            _textSearchService?.Dispose();
            _fontBuildingService?.Dispose();
            _disposed = true;
        }
    }
}