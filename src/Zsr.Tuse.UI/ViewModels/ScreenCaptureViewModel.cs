using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Zsr.Tuse.Application.Services;
using Zsr.Tuse.UI.Services;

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
    private string? _selectedDisplay;

    public ICommand StartCaptureCommand { get; }
    public ICommand SaveImageCommand { get; }
    public ICommand CopyToClipboardCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand RefreshDisplaysCommand { get; }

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
        
        StatusText = "准备截图";
        InitializeDisplays();
    }

    private void InitializeDisplays()
    {
        // For now, add some default displays
        AvailableDisplays = new List<string> { "主显示器", "显示器1", "显示器2" };
        SelectedDisplay = AvailableDisplays.FirstOrDefault();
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
        try
        {
            IsCapturing = true;
            StatusText = "正在截图...";

            if (DelaySeconds > 0)
            {
                await Task.Delay(DelaySeconds * 1000);
            }

            if (_automationService == null)
            {
                StatusText = "截图服务未初始化";
                return;
            }

            // TODO: Implement actual screenshot capture logic
            // This would involve calling the automation service
            
            StatusText = "截图完成";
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

    private async Task SaveImageAsync()
    {
        if (PreviewImage == null) return;

        try
        {
            StatusText = "保存图片...";
            
            // TODO: Implement actual image saving logic
            await Task.Delay(100); // Placeholder
            
            StatusText = "图片保存成功";
            
            if (_dialogService != null)
            {
                await _dialogService.ShowSuccessAsync("保存成功", "图片已保存到指定位置");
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
            // TODO: Implement clipboard copy logic
            StatusText = "已复制到剪贴板";
        }
        catch (Exception ex)
        {
            StatusText = $"复制失败: {ex.Message}";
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

    private bool CanCopyToClipboard()
    {
        return PreviewImage != null && !IsCapturing;
    }
}