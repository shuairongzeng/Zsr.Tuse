using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using HandyControl.Themes;
using System.Diagnostics;

namespace Zsr.Tuse.UI.Services;

public class ThemeService : IThemeService
{
    private bool _isDarkTheme = false;
    private readonly IConfigurationService _configService;
    private readonly Stopwatch _themeChangeStopwatch = new Stopwatch();

    public bool IsDarkTheme 
    { 
        get => _isDarkTheme; 
        private set 
        { 
            if (_isDarkTheme != value)
            {
                _isDarkTheme = value;
                ThemeChanged?.Invoke(this, value);
            }
        } 
    }

    public event EventHandler<bool>? ThemeChanged;

    public ThemeService(IConfigurationService configService)
    {
        _configService = configService;
        
        // 初始化时加载保存的主题设置
        IsDarkTheme = _configService.GetValue("UI.EnableDarkTheme", false);
        ApplyTheme();
    }

    public void SetTheme(bool isDarkTheme)
    {
        _themeChangeStopwatch.Restart();
        
        try
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                // Use HandyControls ThemeManager API
                ThemeManager.Current.ApplicationTheme = 
                    isDarkTheme ? ApplicationTheme.Dark : ApplicationTheme.Light;

                // Update custom color resources
                UpdateCustomColorResources(isDarkTheme);

                IsDarkTheme = isDarkTheme;
                _configService.SetValue("UI.EnableDarkTheme", isDarkTheme);
            });
        }
        catch (Exception ex)
        {
            // In a real application, you might want to log this error
            System.Diagnostics.Debug.WriteLine($"Failed to set theme: {ex.Message}");
        }
        finally
        {
            _themeChangeStopwatch.Stop();
            Debug.WriteLine($"Theme change took: {_themeChangeStopwatch.ElapsedMilliseconds}ms");
        }
    }

    private void ApplyTheme()
    {
        SetTheme(_isDarkTheme);
    }

    private void UpdateCustomColorResources(bool isDarkTheme)
    {
        if (System.Windows.Application.Current?.Resources == null) return;

        try
        {
            // Define color schemes
            var lightColors = new Dictionary<string, Color>
            {
                ["BackgroundBrush"] = Color.FromRgb(250, 250, 250),
                ["ForegroundBrush"] = Color.FromRgb(33, 33, 33),
                ["SecondaryBackgroundBrush"] = Color.FromRgb(240, 240, 240),
                ["BorderBrush"] = Color.FromRgb(224, 224, 224),
                ["AccentBrush"] = Color.FromRgb(33, 150, 243)
            };

            var darkColors = new Dictionary<string, Color>
            {
                ["BackgroundBrush"] = Color.FromRgb(18, 18, 18),
                ["ForegroundBrush"] = Color.FromRgb(255, 255, 255),
                ["SecondaryBackgroundBrush"] = Color.FromRgb(33, 33, 33),
                ["BorderBrush"] = Color.FromRgb(64, 64, 64),
                ["AccentBrush"] = Color.FromRgb(100, 181, 246)
            };

            var colors = isDarkTheme ? darkColors : lightColors;

            foreach (var colorPair in colors)
            {
                var brush = new SolidColorBrush(colorPair.Value);
                brush.Freeze();
                System.Windows.Application.Current.Resources[colorPair.Key] = brush;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to update custom colors: {ex.Message}");
        }
    }
}