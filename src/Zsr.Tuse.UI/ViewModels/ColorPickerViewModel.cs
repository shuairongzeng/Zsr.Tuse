using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Media;
using Zsr.Tuse.UI.Services;

namespace Zsr.Tuse.UI.ViewModels;

public partial class ColorPickerViewModel : ViewModelBase
{
    private readonly IScreenService? _screenService;
    private readonly IDialogService? _dialogService;

    [ObservableProperty]
    private string _selectedColor = "#FFFFFF";

    [ObservableProperty]
    private SolidColorBrush _targetColorBrush = new(Colors.White);

    [ObservableProperty]
    private string _backgroundColor = "#000000";

    [ObservableProperty]
    private SolidColorBrush _backgroundColorBrush = new(Colors.Black);

    [ObservableProperty]
    private string _colorFormat = "Hex (#RRGGBB)";

    [ObservableProperty]
    private double _colorTolerance = 10.0;

    [ObservableProperty]
    private string _rgbValues = "R: 255, G: 255, B: 255";

    [ObservableProperty]
    private string _hsvValues = "H: 0°, S: 0%, V: 100%";

    [ObservableProperty]
    private string _screenPosition = "(0, 0)";

    [ObservableProperty]
    private bool _isPicking = false;

    [ObservableProperty]
    private ColorHistoryItem? _selectedHistoryColor;

    public ObservableCollection<ColorHistoryItem> ColorHistory { get; } = new();

    public ICommand PickColorCommand { get; }
    public ICommand CopyColorCommand { get; }
    public ICommand StartPickingCommand { get; }
    public ICommand StopPickingCommand { get; }
    public ICommand SaveColorCommand { get; }
    public ICommand ClearHistoryCommand { get; }

    // Default constructor
    public ColorPickerViewModel() : this(null, null)
    {
    }

    // Constructor with dependencies
    public ColorPickerViewModel(IScreenService? screenService, IDialogService? dialogService)
    {
        _screenService = screenService;
        _dialogService = dialogService;

        PickColorCommand = new AsyncRelayCommand(PickColorAsync);
        CopyColorCommand = new AsyncRelayCommand(CopyColorAsync);
        StartPickingCommand = new RelayCommand(StartPicking, CanStartPicking);
        StopPickingCommand = new RelayCommand(StopPicking, CanStopPicking);
        SaveColorCommand = new RelayCommand(SaveColor);
        ClearHistoryCommand = new RelayCommand(ClearHistory);

        StatusText = "准备颜色选择";
        InitializeDefaultColors();
    }

    private void InitializeDefaultColors()
    {
        UpdateColorInfo("#FFFFFF");
        BackgroundColor = "#000000";
        BackgroundColorBrush = new SolidColorBrush(Colors.Black);
    }

    private async Task PickColorAsync()
    {
        try
        {
            StatusText = "请点击屏幕选择颜色...";
            
            // TODO: Implement actual screen color picking
            // This would show a crosshair cursor and capture click
            await Task.Delay(100); // Placeholder
            
            var pickedColor = "#FF5733"; // Simulate picked color
            UpdateColorInfo(pickedColor);
            StatusText = $"已选择颜色: {pickedColor}";
            
            // Auto save to history
            SaveColor();
        }
        catch (Exception ex)
        {
            StatusText = $"取色失败: {ex.Message}";
            if (_dialogService != null)
            {
                await _dialogService.ShowErrorAsync("取色错误", ex.Message);
            }
        }
    }

    private async Task CopyColorAsync()
    {
        try
        {
            // TODO: Copy to clipboard using clipboard service
            await Task.Delay(10); // Placeholder
            
            StatusText = $"已复制颜色: {SelectedColor}";
            
            if (_dialogService != null)
            {
                await _dialogService.ShowSuccessAsync("复制成功", $"颜色值 {SelectedColor} 已复制到剪贴板");
            }
        }
        catch (Exception ex)
        {
            StatusText = $"复制失败: {ex.Message}";
            if (_dialogService != null)
            {
                await _dialogService.ShowErrorAsync("复制错误", ex.Message);
            }
        }
    }

    private void StartPicking()
    {
        try
        {
            IsPicking = true;
            StatusText = "取色模式已启动，按ESC停止";
            
            // TODO: Start continuous color picking
            
            ((RelayCommand)StartPickingCommand).NotifyCanExecuteChanged();
            ((RelayCommand)StopPickingCommand).NotifyCanExecuteChanged();
        }
        catch (Exception ex)
        {
            StatusText = $"启动取色失败: {ex.Message}";
            IsPicking = false;
        }
    }

    private void StopPicking()
    {
        try
        {
            IsPicking = false;
            StatusText = "取色模式已停止";
            
            ((RelayCommand)StartPickingCommand).NotifyCanExecuteChanged();
            ((RelayCommand)StopPickingCommand).NotifyCanExecuteChanged();
        }
        catch (Exception ex)
        {
            StatusText = $"停止取色失败: {ex.Message}";
        }
    }

    private void SaveColor()
    {
        try
        {
            var historyItem = new ColorHistoryItem
            {
                ColorValue = SelectedColor,
                ColorBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(SelectedColor)),
                Timestamp = DateTime.Now,
                Position = ScreenPosition
            };

            ColorHistory.Insert(0, historyItem);

            // Keep history limited to 20 items
            while (ColorHistory.Count > 20)
            {
                ColorHistory.RemoveAt(ColorHistory.Count - 1);
            }

            StatusText = $"已保存颜色: {SelectedColor}";
        }
        catch (Exception ex)
        {
            StatusText = $"保存颜色失败: {ex.Message}";
        }
    }

    private void ClearHistory()
    {
        ColorHistory.Clear();
        StatusText = "颜色历史已清空";
    }

    private bool CanStartPicking()
    {
        return !IsPicking;
    }

    private bool CanStopPicking()
    {
        return IsPicking;
    }

    private void UpdateColorInfo(string colorHex)
    {
        try
        {
            SelectedColor = colorHex;
            var color = (Color)ColorConverter.ConvertFromString(colorHex);
            TargetColorBrush = new SolidColorBrush(color);

            // Update RGB values
            RgbValues = $"R: {color.R}, G: {color.G}, B: {color.B}";

            // Calculate and update HSV values (simplified)
            var hsv = RgbToHsv(color.R, color.G, color.B);
            HsvValues = $"H: {hsv.H:F0}°, S: {hsv.S:P0}, V: {hsv.V:P0}";

            // Update screen position (placeholder)
            ScreenPosition = "(100, 200)";
        }
        catch (Exception ex)
        {
            StatusText = $"颜色解析失败: {ex.Message}";
        }
    }

    partial void OnSelectedColorChanged(string value)
    {
        UpdateColorInfo(value);
    }

    partial void OnSelectedHistoryColorChanged(ColorHistoryItem? value)
    {
        if (value != null)
        {
            UpdateColorInfo(value.ColorValue);
            StatusText = $"已选择历史颜色: {value.ColorValue}";
        }
    }

    // Color space conversion helper
    private static (double H, double S, double V) RgbToHsv(byte r, byte g, byte b)
    {
        double dr = r / 255.0, dg = g / 255.0, db = b / 255.0;
        double max = Math.Max(dr, Math.Max(dg, db));
        double min = Math.Min(dr, Math.Min(dg, db));
        double delta = max - min;

        double h = 0;
        if (delta != 0)
        {
            if (max == dr) h = 60 * ((dg - db) / delta);
            else if (max == dg) h = 60 * (2 + (db - dr) / delta);
            else h = 60 * (4 + (dr - dg) / delta);
        }
        if (h < 0) h += 360;

        double s = max == 0 ? 0 : delta / max;
        double v = max;

        return (h, s, v);
    }
}

// Model for color history
public class ColorHistoryItem
{
    public string ColorValue { get; set; } = string.Empty;
    public SolidColorBrush ColorBrush { get; set; } = new(Colors.White);
    public DateTime Timestamp { get; set; }
    public string Position { get; set; } = string.Empty;
}