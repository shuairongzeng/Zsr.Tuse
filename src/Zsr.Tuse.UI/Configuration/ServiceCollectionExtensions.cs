using Microsoft.Extensions.DependencyInjection;
using Zsr.Tuse.Application.Configuration;
using Zsr.Tuse.UI.Services;
using Zsr.Tuse.UI.ViewModels;

namespace Zsr.Tuse.UI.Configuration;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// 注册UI层服务和ViewModels
    /// </summary>
    public static IServiceCollection AddUIServices(this IServiceCollection services)
    {
        // Register Application layer services first
        services.AddZsrTuseServices();

        // Register UI Services
        services.AddSingleton<IConfigurationService, ConfigurationService>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<IFileService, FileService>();
        services.AddSingleton<IScreenService, ScreenService>();
        services.AddSingleton<IThemeService, ThemeService>();

        // Register ViewModels
        services.AddTransient<ScreenCaptureViewModel>();
        services.AddTransient<FontBuilderViewModel>();
        services.AddTransient<TextSearchViewModel>();
        services.AddTransient<ColorPickerViewModel>();

        // Register factories for ViewModels
        services.AddTransient<Func<ScreenCaptureViewModel>>(provider => () => provider.GetRequiredService<ScreenCaptureViewModel>());
        services.AddTransient<Func<FontBuilderViewModel>>(provider => () => provider.GetRequiredService<FontBuilderViewModel>());
        services.AddTransient<Func<TextSearchViewModel>>(provider => () => provider.GetRequiredService<TextSearchViewModel>());
        services.AddTransient<Func<ColorPickerViewModel>>(provider => () => provider.GetRequiredService<ColorPickerViewModel>());

        // Register MainWindowViewModel after factories
        services.AddTransient<MainWindowViewModel>();

        return services;
    }

    /// <summary>
    /// 注册UI层服务和ViewModels，使用自定义配置
    /// </summary>
    public static IServiceCollection AddUIServices(this IServiceCollection services, Action<ZsrTuseOptions> configureOptions)
    {
        // Register Application layer services with custom configuration
        services.AddZsrTuseServices(configureOptions);

        // Register UI Services
        services.AddSingleton<IConfigurationService, ConfigurationService>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<IFileService, FileService>();
        services.AddSingleton<IScreenService, ScreenService>();
        services.AddSingleton<IThemeService, ThemeService>();

        // Register ViewModels
        services.AddTransient<ScreenCaptureViewModel>();
        services.AddTransient<FontBuilderViewModel>();
        services.AddTransient<TextSearchViewModel>();
        services.AddTransient<ColorPickerViewModel>();

        // Register factories for ViewModels
        services.AddTransient<Func<ScreenCaptureViewModel>>(provider => () => provider.GetRequiredService<ScreenCaptureViewModel>());
        services.AddTransient<Func<FontBuilderViewModel>>(provider => () => provider.GetRequiredService<FontBuilderViewModel>());
        services.AddTransient<Func<TextSearchViewModel>>(provider => () => provider.GetRequiredService<TextSearchViewModel>());
        services.AddTransient<Func<ColorPickerViewModel>>(provider => () => provider.GetRequiredService<ColorPickerViewModel>());

        // Register MainWindowViewModel after factories
        services.AddTransient<MainWindowViewModel>();

        return services;
    }
}