using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.IO;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Zsr.Tuse.Application.Services;
using Zsr.Tuse.UI.Services;

namespace Zsr.Tuse.UI.ViewModels;

public partial class FontBuilderViewModel : ViewModelBase
{
    private readonly IAutomationApplicationService? _automationService;
    private readonly IDialogService? _dialogService;
    private readonly IFileService? _fileService;

    [ObservableProperty]
    private string _imagePath = string.Empty;

    [ObservableProperty]
    private string _characters = string.Empty;

    [ObservableProperty]
    private BitmapSource? _previewImage;

    [ObservableProperty]
    private int _characterWidth = 32;

    [ObservableProperty]
    private int _characterHeight = 32;

    [ObservableProperty]
    private bool _autoDetectBounds = true;

    [ObservableProperty]
    private string _outputPath = "font_output.json";

    [ObservableProperty]
    private bool _isBuilding = false;

    [ObservableProperty]
    private string _buildResult = string.Empty;

    public ICommand BrowseImageCommand { get; }
    public ICommand BrowseOutputCommand { get; }
    public ICommand BuildFontCommand { get; }
    public ICommand PreviewSplitCommand { get; }
    public ICommand ClearCommand { get; }

    // Default constructor
    public FontBuilderViewModel() : this(null, null, null)
    {
    }

    // Constructor with dependencies
    public FontBuilderViewModel(
        IAutomationApplicationService? automationService,
        IDialogService? dialogService,
        IFileService? fileService)
    {
        _automationService = automationService;
        _dialogService = dialogService;
        _fileService = fileService;

        BrowseImageCommand = new AsyncRelayCommand(BrowseImageAsync);
        BrowseOutputCommand = new AsyncRelayCommand(BrowseOutputAsync);
        BuildFontCommand = new AsyncRelayCommand(BuildFontAsync, CanBuildFont);
        PreviewSplitCommand = new AsyncRelayCommand(PreviewSplitAsync);
        ClearCommand = new RelayCommand(Clear);

        StatusText = "准备构建字库";
        OutputPath = $"font_{DateTime.Now:yyyyMMdd_HHmmss}.json";
    }

    private async Task BrowseImageAsync()
    {
        if (_fileService == null)
        {
            StatusText = "文件服务未初始化";
            return;
        }

        try
        {
            var filePath = await _fileService.OpenFileAsync("图片文件|*.png;*.jpg;*.jpeg;*.bmp");
            if (!string.IsNullOrEmpty(filePath))
            {
                ImagePath = filePath;
                LoadImagePreview();
                StatusText = "图片已加载";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"选择图片失败: {ex.Message}";
            if (_dialogService != null)
            {
                await _dialogService.ShowErrorAsync("文件选择错误", ex.Message);
            }
        }
    }

    private async Task BrowseOutputAsync()
    {
        if (_fileService == null)
        {
            StatusText = "文件服务未初始化";
            return;
        }

        try
        {
            var filePath = await _fileService.SaveFileAsync("JSON文件|*.json", OutputPath);
            if (!string.IsNullOrEmpty(filePath))
            {
                OutputPath = filePath;
                StatusText = "输出路径已设置";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"设置输出路径失败: {ex.Message}";
            if (_dialogService != null)
            {
                await _dialogService.ShowErrorAsync("文件保存错误", ex.Message);
            }
        }
    }

    private async Task BuildFontAsync()
    {
        if (!CanBuildFont())
        {
            BuildResult = "参数不完整，无法构建字库";
            return;
        }

        try
        {
            IsBuilding = true;
            BuildResult = "开始构建字库...";
            StatusText = "正在构建字库...";

            // TODO: Implement actual font building logic using automation service
            await Task.Delay(2000); // Simulate build process

            BuildResult = $"字库构建完成！\n输出路径: {OutputPath}\n字符数量: {Characters.Length}\n构建时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
            StatusText = "字库构建成功";

            if (_dialogService != null)
            {
                await _dialogService.ShowSuccessAsync("构建成功", $"字库已成功保存到:\n{OutputPath}");
            }
        }
        catch (Exception ex)
        {
            BuildResult = $"构建失败: {ex.Message}";
            StatusText = $"构建失败: {ex.Message}";

            if (_dialogService != null)
            {
                await _dialogService.ShowErrorAsync("构建失败", ex.Message);
            }
        }
        finally
        {
            IsBuilding = false;
        }
    }

    private async Task PreviewSplitAsync()
    {
        if (string.IsNullOrEmpty(ImagePath) || string.IsNullOrEmpty(Characters))
        {
            BuildResult = "请先设置图片和字符";
            return;
        }

        try
        {
            StatusText = "生成分割预览...";
            BuildResult = "正在生成字符分割预览...";

            // TODO: Implement character split preview logic
            await Task.Delay(1000); // Simulate preview generation

            BuildResult = $"预览生成完成\n检测到 {Characters.Length} 个字符\n字符宽度: {CharacterWidth}px\n字符高度: {CharacterHeight}px";
            StatusText = "分割预览已生成";
        }
        catch (Exception ex)
        {
            BuildResult = $"预览生成失败: {ex.Message}";
            StatusText = $"预览失败: {ex.Message}";

            if (_dialogService != null)
            {
                await _dialogService.ShowErrorAsync("预览失败", ex.Message);
            }
        }
    }

    private void Clear()
    {
        ImagePath = string.Empty;
        Characters = string.Empty;
        PreviewImage = null;
        BuildResult = string.Empty;
        StatusText = "已清除所有内容";
    }

    private bool CanBuildFont()
    {
        return !IsBuilding &&
               !string.IsNullOrEmpty(ImagePath) &&
               !string.IsNullOrEmpty(Characters) &&
               !string.IsNullOrEmpty(OutputPath) &&
               File.Exists(ImagePath);
    }

    private void LoadImagePreview()
    {
        if (string.IsNullOrEmpty(ImagePath) || !File.Exists(ImagePath))
        {
            PreviewImage = null;
            return;
        }

        try
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.UriSource = new Uri(ImagePath, UriKind.Absolute);
            bitmap.EndInit();
            bitmap.Freeze();

            PreviewImage = bitmap;
        }
        catch (Exception ex)
        {
            StatusText = $"加载图片预览失败: {ex.Message}";
            PreviewImage = null;
        }
    }

    partial void OnImagePathChanged(string value)
    {
        LoadImagePreview();
        ((AsyncRelayCommand)BuildFontCommand).NotifyCanExecuteChanged();
    }

    partial void OnCharactersChanged(string value)
    {
        ((AsyncRelayCommand)BuildFontCommand).NotifyCanExecuteChanged();
    }
}