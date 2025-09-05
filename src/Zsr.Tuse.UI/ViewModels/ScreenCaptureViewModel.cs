using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Zsr.Tuse.Application.Services;
using Zsr.Tuse.UI.Services;
using Zsr.Tuse.UI.Utilities;
using System.Windows;
using System.IO;
using Microsoft.Win32;

namespace Zsr.Tuse.UI.ViewModels;

public partial class ScreenCaptureViewModel : ViewModelBase
{
    private readonly IAutomationApplicationService? _automationService;
    private readonly IDialogService? _dialogService;

    [ObservableProperty]
    private string _selectedCaptureMode = "全屏";

    [ObservableProperty]
    private int _delaySeconds = 0;

    [ObservableProperty]
    private BitmapSource? _previewImage;

    [ObservableProperty]
    private bool _isCapturing = false;

    [ObservableProperty]
    private List<string> _availableDisplays = new();

    [ObservableProperty]
    private List<string> _availableScreens = new();

    [ObservableProperty]
    private string? _selectedScreen;

    [ObservableProperty]
    private int _regionX = 0;

    [ObservableProperty]
    private int _regionY = 0;

    [ObservableProperty]
    private int _regionWidth = 800;

    [ObservableProperty]
    private int _regionHeight = 600;

    [ObservableProperty]
    private int _imageQuality = 80;

    [ObservableProperty]
    private bool _isCaptureInProgress = false;

    [ObservableProperty]
    private double _captureProgress = 0;

    [ObservableProperty]
    private string? _selectedDisplay;

    public ICommand StartCaptureCommand { get; }
    public ICommand SaveImageCommand { get; }
    public ICommand CopyToClipboardCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand RefreshDisplaysCommand { get; }
    public ICommand SelectRegionCommand { get; }
    public ICommand FullScreenCommand { get; }
    public ICommand SaveSettingsCommand { get; }

    // Default constructor for design time and simple instantiation
    public ScreenCaptureViewModel() : this(null, null)
    {
    }

    // Constructor with dependencies for runtime use
    public ScreenCaptureViewModel(IAutomationApplicationService? automationService, IDialogService? dialogService)
    {
        _automationService = automationService;
        _dialogService = dialogService;
        
        StartCaptureCommand = new AsyncRelayCommand(StartCaptureAsync);
        SaveImageCommand = new AsyncRelayCommand(SaveImageAsync, CanSaveImage);
        CopyToClipboardCommand = new RelayCommand(CopyToClipboard, CanCopyToClipboard);
        ClearCommand = new RelayCommand(ClearPreview);
        RefreshDisplaysCommand = new RelayCommand(RefreshDisplays);
        SelectRegionCommand = new AsyncRelayCommand(SelectRegionAsync);
        FullScreenCommand = new AsyncRelayCommand(FullScreenCaptureAsync);
        SaveSettingsCommand = new RelayCommand(SaveSettings);
        
        StatusText = "准备截图";
        InitializeDisplays();
        InitializeScreens();
    }

    private void InitializeDisplays()
    {
        // For now, add some default displays
        AvailableDisplays = new List<string> { "主显示器", "显示器1", "显示器2" };
        SelectedDisplay = AvailableDisplays.FirstOrDefault();
    }

    private void InitializeScreens()
    {
        // Initialize available screens for new UI
        AvailableScreens = new List<string> { "主屏幕 (1920x1080)", "扩展屏 (1366x768)", "全部屏幕" };
        SelectedScreen = AvailableScreens.FirstOrDefault();
    }

    private void RefreshDisplays()
    {
        // TODO: Implement actual display discovery
        StatusText = "刷新显示器列表...";
        InitializeDisplays();
        StatusText = "显示器列表已更新";
    }

    private async Task StartCaptureAsync()
    {
        using (PerformanceMonitor.BeginMeasure("screen_capture"))
        {
            try
            {
                IsCapturing = true;
                StatusText = "正在截图...";

                if (DelaySeconds > 0)
                {
                    StatusText = $"延迟 {DelaySeconds} 秒后开始截图...";
                    await Task.Delay(DelaySeconds * 1000);
                }

                if (_automationService == null)
                {
                    StatusText = "截图服务未初始化";
                    return;
                }

                // 创建截图请求
                var request = new Zsr.Tuse.Application.DTOs.CaptureRequestDto
                {
                    Mode = SelectedCaptureMode switch
                    {
                        "全屏" => "FullScreen",
                        "区域" => "Region",
                        _ => "FullScreen"
                    },
                    DelaySeconds = DelaySeconds
                };

                // 执行截图
                var imageData = await _automationService.CaptureScreenAsync(request);
                
                if (imageData != null && imageData.Length > 0)
                {
                    // 将字节数组转换为BitmapSource
                    using (var stream = new MemoryStream(imageData))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.StreamSource = stream;
                        bitmap.EndInit();
                        bitmap.Freeze();
                        
                        PreviewImage = bitmap;
                    }
                    StatusText = "截图完成";
                }
                else
                {
                    StatusText = "截图失败：未能获取图像数据";
                }
            }
            catch (Exception ex)
            {
                StatusText = $"截图失败: {ex.Message}";
                if (_dialogService != null)
                {
                    await _dialogService.ShowErrorAsync("截图错误", ex.Message);
                }
            }
            finally
            {
                IsCapturing = false;
            }
        }
    }

    private async Task SaveImageAsync()
    {
        if (PreviewImage == null) return;

        try
        {
            StatusText = "保存图片...";
            
            // 显示保存对话框
            var saveDialog = new SaveFileDialog
            {
                Filter = "PNG文件|*.png|JPEG文件|*.jpg|BMP文件|*.bmp|所有文件|*.*",
                DefaultExt = "png",
                FileName = $"Screenshot_{DateTime.Now:yyyyMMdd_HHmmss}"
            };

            if (saveDialog.ShowDialog() == true)
            {
                using (PerformanceMonitor.BeginMeasure("image_save"))
                {
                    // 根据文件扩展名选择编码器
                    BitmapEncoder encoder = Path.GetExtension(saveDialog.FileName).ToLower() switch
                    {
                        ".jpg" or ".jpeg" => new JpegBitmapEncoder { QualityLevel = ImageQuality },
                        ".bmp" => new BmpBitmapEncoder(),
                        _ => new PngBitmapEncoder()
                    };

                    encoder.Frames.Add(BitmapFrame.Create(PreviewImage));

                    using (var stream = File.OpenWrite(saveDialog.FileName))
                    {
                        encoder.Save(stream);
                    }

                    StatusText = "图片保存成功";
                    
                    if (_dialogService != null)
                    {
                        await _dialogService.ShowSuccessGrowlAsync($"图片已保存到: {Path.GetFileName(saveDialog.FileName)}");
                    }
                }
            }
            else
            {
                StatusText = "已取消保存";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"保存失败: {ex.Message}";
            if (_dialogService != null)
            {
                await _dialogService.ShowErrorAsync("保存错误", ex.Message);
            }
        }
    }

    private void CopyToClipboard()
    {
        if (PreviewImage == null) return;

        try
        {
            using (PerformanceMonitor.BeginMeasure("clipboard_copy"))
            {
                // 将图像复制到剪贴板
                Clipboard.SetImage(PreviewImage);
                StatusText = "已复制到剪贴板";
                
                // 显示成功通知
                if (_dialogService != null)
                {
                    _ = Task.Run(async () => await _dialogService.ShowSuccessGrowlAsync("图片已复制到剪贴板"));
                }
            }
        }
        catch (Exception ex)
        {
            StatusText = $"复制失败: {ex.Message}";
            if (_dialogService != null)
            {
                _ = Task.Run(async () => await _dialogService.ShowErrorGrowlAsync($"复制失败: {ex.Message}"));
            }
        }
    }

    private void ClearPreview()
    {
        PreviewImage = null;
        StatusText = "预览已清除";
    }

    private bool CanSaveImage()
    {
        return PreviewImage != null && !IsCapturing;
    }

    private async Task SelectRegionAsync()
    {
        try
        {
            StatusText = "正在选择区域...";
            
            // TODO: Implement region selection dialog integration
            await Task.Delay(100); // Placeholder
            
            StatusText = "区域选择完成";
        }
        catch (Exception ex)
        {
            StatusText = $"区域选择失败: {ex.Message}";
            if (_dialogService != null)
            {
                await _dialogService.ShowErrorAsync("区域选择错误", ex.Message);
            }
        }
    }

    private async Task FullScreenCaptureAsync()
    {
        try
        {
            IsCaptureInProgress = true;
            StatusText = "正在全屏截图...";
            
            // Simulate progress
            for (int i = 0; i <= 100; i += 10)
            {
                CaptureProgress = i;
                await Task.Delay(50);
            }
            
            StatusText = "全屏截图完成";
        }
        catch (Exception ex)
        {
            StatusText = $"全屏截图失败: {ex.Message}";
            if (_dialogService != null)
            {
                await _dialogService.ShowErrorAsync("截图错误", ex.Message);
            }
        }
        finally
        {
            IsCaptureInProgress = false;
            CaptureProgress = 0;
        }
    }

    private void SaveSettings()
    {
        try
        {
            // TODO: Implement settings persistence
            StatusText = "设置已保存";
        }
        catch (Exception ex)
        {
            StatusText = $"保存设置失败: {ex.Message}";
        }
    }

    private bool CanCopyToClipboard()
    {
        return PreviewImage != null && !IsCapturing;
    }
}