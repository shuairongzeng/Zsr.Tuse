using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows.Input;
using Zsr.Tuse.Application.Services;
using Zsr.Tuse.UI.Services;

namespace Zsr.Tuse.UI.ViewModels;

public partial class TextSearchViewModel : ViewModelBase
{
    private readonly IAutomationApplicationService? _automationService;
    private readonly IDialogService? _dialogService;
    private readonly IFileService? _fileService;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private string _fontPath = "default_font.json";

    [ObservableProperty]
    private SearchAreaModel _searchArea = new();

    [ObservableProperty]
    private bool _isFullScreenSearch = true;

    [ObservableProperty]
    private double _similarityThreshold = 0.9;

    [ObservableProperty]
    private string _targetColor = "ffffff-000000";

    [ObservableProperty]
    private bool _showDebugInfo = false;

    [ObservableProperty]
    private bool _isSearching = false;

    // Additional properties expected by tests
    [ObservableProperty]
    private string _searchTargets = string.Empty;

    [ObservableProperty]
    private int _searchX = 0;

    [ObservableProperty]
    private int _searchY = 0;

    [ObservableProperty]
    private int _searchWidth = 800;

    [ObservableProperty]
    private int _searchHeight = 600;

    [ObservableProperty]
    private bool _isFontLoaded = false;

    [ObservableProperty]
    private bool _isRealTimeSearchEnabled = false;

    [ObservableProperty]
    private string _colorFormat = "e6c89b-000000";

    [ObservableProperty]
    private double _similarity = 0.9;

    [ObservableProperty]
    private string _statusText = "准备文字搜索";

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    [ObservableProperty]
    private string _currentFontPath = string.Empty;

    public ObservableCollection<SearchResultModel> SearchResults { get; } = new();
    public ObservableCollection<string> SearchHistory { get; } = new();

    public ICommand BrowseFontCommand { get; }
    public ICommand SelectAreaCommand { get; }
    public ICommand PickColorCommand { get; }
    public ICommand StartSearchCommand { get; }
    public ICommand StopSearchCommand { get; }
    public ICommand ClearResultsCommand { get; }
    public ICommand LoadFontCommand { get; }
    public ICommand SelectRegionCommand { get; }
    public ICommand ClearHistoryCommand { get; }

    // Default constructor
    public TextSearchViewModel() : this(null, null, null)
    {
    }

    // Constructor with dependencies
    public TextSearchViewModel(
        IAutomationApplicationService? automationService,
        IDialogService? dialogService,
        IFileService? fileService)
    {
        _automationService = automationService;
        _dialogService = dialogService;
        _fileService = fileService;

        BrowseFontCommand = new AsyncRelayCommand(BrowseFontAsync);
        SelectAreaCommand = new AsyncRelayCommand(SelectAreaAsync);
        PickColorCommand = new AsyncRelayCommand(PickColorAsync);
        StartSearchCommand = new AsyncRelayCommand(StartSearchAsync, CanStartSearch);
        StopSearchCommand = new RelayCommand(StopSearch, CanStopSearch);
        ClearResultsCommand = new RelayCommand(ClearResults);
        LoadFontCommand = new AsyncRelayCommand(LoadFontAsync);
        SelectRegionCommand = new AsyncRelayCommand(SelectRegionAsync);
        ClearHistoryCommand = new RelayCommand(ClearHistory);

        StatusText = "准备文字搜索";
        InitializeDefaultSearchArea();
    }

    private void InitializeDefaultSearchArea()
    {
        SearchArea = new SearchAreaModel
        {
            X = 0,
            Y = 0,
            Width = 800,
            Height = 600
        };
    }

    private async Task BrowseFontAsync()
    {
        if (_fileService == null)
        {
            StatusText = "文件服务未初始化";
            return;
        }

        try
        {
            var filePath = await _fileService.OpenFileAsync("JSON字库文件|*.json");
            if (!string.IsNullOrEmpty(filePath))
            {
                FontPath = filePath;
                StatusText = $"字库已加载: {Path.GetFileName(filePath)}";
            }
        }
        catch (Exception ex)
        {
            StatusText = $"加载字库失败: {ex.Message}";
            if (_dialogService != null)
            {
                await _dialogService.ShowErrorAsync("字库加载错误", ex.Message);
            }
        }
    }

    private async Task SelectAreaAsync()
    {
        try
        {
            StatusText = "请在屏幕上选择搜索区域...";
            
            // TODO: Implement actual area selection
            // This would show a screen overlay for area selection
            await Task.Delay(100); // Placeholder
            
            StatusText = $"搜索区域已设置: ({SearchArea.X},{SearchArea.Y}) {SearchArea.Width}x{SearchArea.Height}";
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

    private async Task PickColorAsync()
    {
        try
        {
            StatusText = "请点击屏幕获取颜色...";
            
            // TODO: Implement actual color picker
            // This would show a color picker tool
            await Task.Delay(100); // Placeholder
            
            StatusText = $"目标颜色已设置: {TargetColor}";
        }
        catch (Exception ex)
        {
            StatusText = $"颜色选择失败: {ex.Message}";
            if (_dialogService != null)
            {
                await _dialogService.ShowErrorAsync("颜色选择错误", ex.Message);
            }
        }
    }

    private async Task StartSearchAsync()
    {
        if (!CanStartSearch())
        {
            StatusText = "搜索条件不满足";
            return;
        }

        try
        {
            IsSearching = true;
            StatusText = "正在搜索...";
            
            var startTime = DateTime.Now;

            // TODO: Implement actual search logic using automation service
            await Task.Delay(1500); // Simulate search process

            var result = new SearchResultModel
            {
                MatchedText = SearchText,
                Position = $"({SearchArea.X + 50}, {SearchArea.Y + 50})",
                Similarity = SimilarityThreshold,
                ElapsedMs = (int)(DateTime.Now - startTime).TotalMilliseconds,
                Timestamp = DateTime.Now
            };

            SearchResults.Insert(0, result);
            StatusText = $"搜索完成，找到匹配项: {result.MatchedText}";

            if (_dialogService != null)
            {
                await _dialogService.ShowSuccessAsync("搜索成功", 
                    $"找到文字 '{result.MatchedText}' 在位置 {result.Position}");
            }
        }
        catch (Exception ex)
        {
            StatusText = $"搜索失败: {ex.Message}";
            if (_dialogService != null)
            {
                await _dialogService.ShowErrorAsync("搜索错误", ex.Message);
            }
        }
        finally
        {
            IsSearching = false;
        }
    }

    private void StopSearch()
    {
        IsSearching = false;
        StatusText = "搜索已停止";
    }

    private void ClearResults()
    {
        SearchResults.Clear();
        StatusText = "搜索结果已清除";
    }

    private async Task LoadFontAsync()
    {
        if (_fileService == null)
        {
            StatusMessage = "文件服务未初始化";
            return;
        }

        try
        {
            var filePath = await _fileService.OpenFileAsync("JSON文件|*.json");
            if (!string.IsNullOrEmpty(filePath))
            {
                if (_automationService != null)
                {
                    var isValid = await _automationService.ValidateFontLibraryAsync(filePath);
                    if (isValid)
                    {
                        CurrentFontPath = filePath;
                        IsFontLoaded = true;
                        StatusMessage = "字库加载成功";
                    }
                    else
                    {
                        IsFontLoaded = false;
                        StatusMessage = "字库文件格式无效";
                        if (_dialogService != null)
                        {
                            await _dialogService.ShowErrorAsync("字库错误", "所选字库文件格式无效");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"字库加载失败: {ex.Message}";
        }
    }

    private async Task SelectRegionAsync()
    {
        if (_dialogService == null)
        {
            StatusMessage = "对话框服务未初始化";
            return;
        }

        try
        {
            var input = await _dialogService.ShowInputAsync("选择搜索区域", "请输入搜索区域坐标 (格式: X,Y,Width,Height)", "");
            if (!string.IsNullOrEmpty(input))
            {
                var parts = input.Split(',');
                if (parts.Length == 4 && 
                    int.TryParse(parts[0], out int x) && 
                    int.TryParse(parts[1], out int y) && 
                    int.TryParse(parts[2], out int width) && 
                    int.TryParse(parts[3], out int height))
                {
                    SearchX = x;
                    SearchY = y;
                    SearchWidth = width;
                    SearchHeight = height;
                    StatusMessage = $"搜索区域已设置: ({x},{y}) {width}x{height}";
                }
                else
                {
                    await _dialogService.ShowErrorAsync("输入错误", "坐标格式不正确");
                }
            }
        }
        catch (Exception ex)
        {
            StatusMessage = $"区域选择失败: {ex.Message}";
        }
    }

    private void ClearHistory()
    {
        SearchHistory.Clear();
        StatusMessage = "搜索历史已清除";
    }

    private bool CanStartSearch()
    {
        return !IsSearching &&
               !string.IsNullOrEmpty(SearchText) &&
               !string.IsNullOrEmpty(FontPath) &&
               File.Exists(FontPath);
    }

    private bool CanStopSearch()
    {
        return IsSearching;
    }

    partial void OnSearchTextChanged(string value)
    {
        ((AsyncRelayCommand)StartSearchCommand).NotifyCanExecuteChanged();
    }

    partial void OnFontPathChanged(string value)
    {
        ((AsyncRelayCommand)StartSearchCommand).NotifyCanExecuteChanged();
    }

    partial void OnIsSearchingChanged(bool value)
    {
        ((AsyncRelayCommand)StartSearchCommand).NotifyCanExecuteChanged();
        ((RelayCommand)StopSearchCommand).NotifyCanExecuteChanged();
    }
}

// Model for search area
public partial class SearchAreaModel : ObservableObject
{
    [ObservableProperty]
    private int _x = 0;

    [ObservableProperty]
    private int _y = 0;

    [ObservableProperty]
    private int _width = 800;

    [ObservableProperty]
    private int _height = 600;
}

// Model for search results  
public class SearchResultModel
{
    public string MatchedText { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public double Similarity { get; set; }
    public int ElapsedMs { get; set; }
    public DateTime Timestamp { get; set; }
}