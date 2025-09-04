using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Zsr.Tuse.Application.Services;
using Zsr.Tuse.Core.Interfaces;
using Zsr.Tuse.Infrastructure.ScreenCapture;
using Zsr.Tuse.Infrastructure.ImageProcessing;
using Zsr.Tuse.Infrastructure.Storage;
using Zsr.Tuse.Services;

namespace Zsr.Tuse.Application.Configuration;

/// <summary>
/// 服务集合扩展方法，用于配置依赖注入
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// 添加Zsr.Tuse相关服务
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddZsrTuseServices(this IServiceCollection services)
    {
        // 基础设施层服务
        services.AddSingleton<IScreenCapture, WindowsScreenCaptureService>();
        services.AddSingleton<IImageProcessor, OpenCvImageProcessor>();
        services.AddSingleton<IFontRepository, JsonFontRepository>();

        // 业务服务层
        services.AddScoped<ITextSearchService, TextSearchService>();
        services.AddScoped<IFontBuildingService, FontBuildingService>();

        // 应用服务层
        services.AddScoped<IAutomationApplicationService, AutomationApplicationService>();

        // 日志
        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        return services;
    }

    /// <summary>
    /// 添加带配置的Zsr.Tuse服务
    /// </summary>
    /// <param name="services">服务集合</param>
    /// <param name="configureOptions">配置选项</param>
    /// <returns>服务集合</returns>
    public static IServiceCollection AddZsrTuseServices(
        this IServiceCollection services, 
        Action<ZsrTuseOptions>? configureOptions = null)
    {
        // 配置选项
        if (configureOptions != null)
        {
            services.Configure(configureOptions);
        }
        else
        {
            services.Configure<ZsrTuseOptions>(options =>
            {
                // 默认配置
                options.DefaultFontPath = "my_game_font.json";
                options.DefaultSimilarity = 0.9;
                options.DefaultColorFormat = "e6c89b-000000";
                options.EnableLogging = true;
            });
        }

        // 添加核心服务
        return services.AddZsrTuseServices();
    }
}