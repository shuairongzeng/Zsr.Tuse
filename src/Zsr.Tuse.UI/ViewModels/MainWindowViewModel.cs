using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows.Input;
using Zsr.Tuse.UI.Services;

namespace Zsr.Tuse.UI.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly IDialogService _dialogService;
    private readonly IThemeService _themeService;
    private readonly Func<ScreenCaptureViewModel>? _screenCaptureViewModelFactory;
    private readonly Func<FontBuilderViewModel>? _fontBuilderViewModelFactory;
    private readonly Func<TextSearchViewModel>? _textSearchViewModelFactory;
    private readonly Func<ColorPickerViewModel>? _colorPickerViewModelFactory;

    [ObservableProperty]
    private string _windowTitle = "屏幕自动化工具 - Zsr.Tuse";

    [ObservableProperty]
    private ViewModelBase? _currentView;

    [ObservableProperty]
    private string? _selectedFunction;

    [ObservableProperty]
    private string _statusText = "就绪";

    [ObservableProperty]
    private double _cpuUsage = 0;

    [ObservableProperty]
    private double _memoryUsage = 0;

    [ObservableProperty]
    private FunctionItem? _selectedFunctionItem;

    public ObservableCollection<FunctionItem> Functions { get; }

    public ICommand ScreenCaptureCommand { get; }
    public ICommand FontBuilderCommand { get; }
    public ICommand TextSearchCommand { get; }
    public ICommand ColorPickerCommand { get; }
    public ICommand ExitCommand { get; }
    public ICommand OpenFontCommand { get; }
    public ICommand SaveConfigCommand { get; }
    public ICommand AboutCommand { get; }
    public ICommand SettingsCommand { get; }
    public ICommand ToggleThemeCommand { get; }

    // Constructor for dependency injection
    public MainWindowViewModel(
        IDialogService dialogService,
        IThemeService themeService,
        Func<ScreenCaptureViewModel> screenCaptureViewModelFactory,
        Func<FontBuilderViewModel> fontBuilderViewModelFactory,
        Func<TextSearchViewModel> textSearchViewModelFactory,
        Func<ColorPickerViewModel> colorPickerViewModelFactory)
    {
        _dialogService = dialogService;
        _themeService = themeService;
        _screenCaptureViewModelFactory = screenCaptureViewModelFactory;
        _fontBuilderViewModelFactory = fontBuilderViewModelFactory;
        _textSearchViewModelFactory = textSearchViewModelFactory;
        _colorPickerViewModelFactory = colorPickerViewModelFactory;
        
        // Initialize functions
        Functions = new ObservableCollection<FunctionItem>
        {
            new FunctionItem { Name = "屏幕截图", Tag = "ScreenCapture" },
            new FunctionItem { Name = "字库构建", Tag = "FontBuilder" },
            new FunctionItem { Name = "文字搜索", Tag = "TextSearch" },
            new FunctionItem { Name = "取色器", Tag = "ColorPicker" },
            new FunctionItem { Name = "设置", Tag = "Settings" }
        };
        
        // Initialize commands
        ScreenCaptureCommand = new RelayCommand(SwitchToScreenCapture);
        FontBuilderCommand = new RelayCommand(SwitchToFontBuilder);
        TextSearchCommand = new RelayCommand(SwitchToTextSearch);
        ColorPickerCommand = new RelayCommand(SwitchToColorPicker);
        ExitCommand = new AsyncRelayCommand(ExitApplicationAsync);
        OpenFontCommand = new AsyncRelayCommand(OpenFontAsync);
        SaveConfigCommand = new AsyncRelayCommand(SaveConfigAsync);
        AboutCommand = new AsyncRelayCommand(ShowAboutAsync);
        SettingsCommand = new RelayCommand(SwitchToSettings);
        ToggleThemeCommand = new RelayCommand(ToggleTheme);

        // Set default view
        CurrentView = _screenCaptureViewModelFactory();
    }

    // Constructor for testing with minimal dependencies
    public MainWindowViewModel(IDialogService dialogService)
    {
        _dialogService = dialogService;
        
        // Initialize functions
        Functions = new ObservableCollection<FunctionItem>
        {
            new FunctionItem { Name = "屏幕截图", Tag = "ScreenCapture" },
            new FunctionItem { Name = "字库构建", Tag = "FontBuilder" },
            new FunctionItem { Name = "文字搜索", Tag = "TextSearch" },
            new FunctionItem { Name = "取色器", Tag = "ColorPicker" },
            new FunctionItem { Name = "设置", Tag = "Settings" }
        };
        
        // Initialize commands
        ScreenCaptureCommand = new RelayCommand(SwitchToScreenCapture);
        FontBuilderCommand = new RelayCommand(SwitchToFontBuilder);
        TextSearchCommand = new RelayCommand(SwitchToTextSearch);
        ColorPickerCommand = new RelayCommand(SwitchToColorPicker);
        ExitCommand = new AsyncRelayCommand(ExitApplicationAsync);
        OpenFontCommand = new AsyncRelayCommand(OpenFontAsync);
        SaveConfigCommand = new AsyncRelayCommand(SaveConfigAsync);
        AboutCommand = new AsyncRelayCommand(ShowAboutAsync);
        SettingsCommand = new RelayCommand(SwitchToSettings);

        // Set default view using parameterless constructors
        CurrentView = new ScreenCaptureViewModel();
    }

    partial void OnSelectedFunctionChanged(string? value)
    {
        if (string.IsNullOrEmpty(value)) return;

        switch (value)
        {
            case "ScreenCapture":
                SwitchToScreenCapture();
                break;
            case "FontBuilder":
                SwitchToFontBuilder();
                break;
            case "TextSearch":
                SwitchToTextSearch();
                break;
            case "ColorPicker":
                SwitchToColorPicker();
                break;
        }
    }

    partial void OnSelectedFunctionItemChanged(FunctionItem? value)
    {
        if (value == null) return;

        switch (value.Tag)
        {
            case "ScreenCapture":
                SwitchToScreenCapture();
                break;
            case "FontBuilder":
                SwitchToFontBuilder();
                break;
            case "TextSearch":
                SwitchToTextSearch();
                break;
            case "ColorPicker":
                SwitchToColorPicker();
                break;
            case "Settings":
                SwitchToSettings();
                break;
        }
    }

    private void SwitchToScreenCapture()
    {
        CurrentView?.Dispose();
        CurrentView = _screenCaptureViewModelFactory?.Invoke() ?? new ScreenCaptureViewModel();
        StatusText = "切换到屏幕截图";
    }

    private void SwitchToFontBuilder()
    {
        CurrentView?.Dispose();
        CurrentView = _fontBuilderViewModelFactory?.Invoke() ?? new FontBuilderViewModel();
        StatusText = "切换到字库构建";
    }

    private void SwitchToTextSearch()
    {
        CurrentView?.Dispose();
        CurrentView = _textSearchViewModelFactory?.Invoke() ?? new TextSearchViewModel();
        StatusText = "切换到文字搜索";
    }

    private void SwitchToColorPicker()
    {
        CurrentView?.Dispose();
        CurrentView = _colorPickerViewModelFactory?.Invoke() ?? new ColorPickerViewModel();
        StatusText = "切换到颜色选择器";
    }

    private void SwitchToSettings()
    {
        // 临时实现
        StatusText = "切换到设置";
    }

    private async Task ExitApplicationAsync()
    {
        var confirmed = await _dialogService.ShowConfirmationAsync("确定要退出应用程序吗？");
        if (confirmed)
        {
            // Application exit logic will be handled by the view
            System.Windows.Application.Current?.Shutdown();
        }
    }

    private async Task OpenFontAsync()
    {
        await _dialogService.ShowMessageAsync("打开字库", "打开字库功能");
        StatusText = "打开字库";
    }

    private async Task SaveConfigAsync()
    {
        await _dialogService.ShowMessageAsync("保存配置", "保存配置功能");
        StatusText = "配置已保存";
    }

    private async Task ShowAboutAsync()
    {
        await _dialogService.ShowMessageAsync("关于", "Zsr.Tuse 屏幕自动化工具\n版本: 1.0.0");
        StatusText = "显示关于信息";
    }

    private void ToggleTheme()
    {
        _themeService?.SetTheme(!_themeService.IsDarkTheme);
        StatusText = _themeService?.IsDarkTheme == true ? "已切换到深色主题" : "已切换到浅色主题";
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            CurrentView?.Dispose();
        }
        base.Dispose(disposing);
    }
}

public class FunctionItem
{
    public string Name { get; set; } = string.Empty;
    public string Tag { get; set; } = string.Empty;
}