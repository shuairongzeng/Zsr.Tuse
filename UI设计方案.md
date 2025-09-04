# UI设计方案 - Zsr.Tuse 屏幕自动化工具

## 文档概述

本文档基于现有的分层架构（Core、Services、Infrastructure、Application），为Zsr.Tuse屏幕自动化工具设计现代化的用户界面方案。采用MVVM架构模式，实现业务逻辑与界面逻辑的分离，确保可测试性和可维护性。

## 项目背景

### 现有架构回顾
```
src/
├── Zsr.Tuse.Core/                    # 核心领域层
├── Zsr.Tuse.Services/                # 业务服务层  
├── Zsr.Tuse.Infrastructure/          # 基础设施层
├── Zsr.Tuse.Application/             # 应用层
└── Zsr.TuseApp/                      # UI应用层（待重构）
```

### UI设计目标
1. **现代化界面**：提供直观、美观的用户体验
2. **功能完整**：支持屏幕截图、字库构建、文字搜索等所有核心功能
3. **易于测试**：采用MVVM模式，支持单元测试和UI自动化测试
4. **可扩展性**：模块化设计，便于后续功能扩展
5. **响应式设计**：适配不同屏幕分辨率和DPI设置

## 1. UI架构设计

### 1.1 总体架构

```
Zsr.TuseApp/
├── Views/                           # 视图层
│   ├── MainWindow.xaml             # 主窗口
│   ├── Controls/                   # 自定义控件
│   │   ├── ScreenCaptureControl.xaml
│   │   ├── FontBuilderControl.xaml
│   │   ├── TextSearchControl.xaml
│   │   ├── ColorPickerControl.xaml
│   │   └── ImagePreviewControl.xaml
│   └── Dialogs/                    # 对话框
│       ├── RegionSelectorDialog.xaml
│       ├── SettingsDialog.xaml
│       └── AboutDialog.xaml
├── ViewModels/                     # 视图模型层
│   ├── MainWindowViewModel.cs
│   ├── Controls/
│   │   ├── ScreenCaptureViewModel.cs
│   │   ├── FontBuilderViewModel.cs
│   │   ├── TextSearchViewModel.cs
│   │   └── ColorPickerViewModel.cs
│   └── Base/
│       ├── ViewModelBase.cs
│       └── RelayCommand.cs
├── Models/                         # UI模型层
│   ├── UIModels/
│   │   ├── SearchAreaModel.cs
│   │   ├── FontLibraryModel.cs
│   │   └── SearchResultModel.cs
│   └── Converters/                 # 值转换器
│       ├── BoolToVisibilityConverter.cs
│       └── ColorFormatConverter.cs
├── Services/                       # UI服务层
│   ├── IDialogService.cs
│   ├── IFileService.cs
│   ├── INotificationService.cs
│   └── Implementation/
│       ├── DialogService.cs
│       ├── FileService.cs
│       └── NotificationService.cs
└── Resources/                      # 资源文件
    ├── Styles/
    │   ├── ButtonStyles.xaml
    │   ├── TextBoxStyles.xaml
    │   └── ControlStyles.xaml
    ├── Images/
    │   └── Icons/
    └── Themes/
        ├── LightTheme.xaml
        └── DarkTheme.xaml
```

### 1.2 技术选型

#### UI框架选择：WPF + Material Design
- **WPF (Windows Presentation Foundation)**：成熟的桌面UI框架，支持数据绑定和MVVM
- **Material Design In XAML**：现代化的UI设计语言，提供丰富的控件和动画效果
- **CommunityToolkit.Mvvm**：现代化的MVVM框架，简化ViewModel实现

#### 依赖注入和配置
- **Microsoft.Extensions.DependencyInjection**：依赖注入容器
- **Microsoft.Extensions.Configuration**：配置管理
- **Microsoft.Extensions.Logging**：日志记录

## 2. 核心界面设计

### 2.1 主窗口设计 (MainWindow)

#### 界面布局
```
┌─────────────────────────────────────────────────────────────┐
│ Zsr.Tuse 屏幕自动化工具                         [_] [□] [×] │
├─────────────────────────────────────────────────────────────┤
│ 文件(F) 工具(T) 视图(V) 帮助(H)                           │
├─────────────────────────────────────────────────────────────┤
│ [截图] [字库] [搜索] [设置] [关于]           状态：就绪      │
├─────────────────────────────────────────────────────────────┤
│ ┌─────────────────┐ ┌───────────────────────────────────┐  │
│ │   功能面板      │ │        主工作区                  │  │
│ │                 │ │                                   │  │
│ │ • 屏幕截图      │ │   [根据选择的功能显示不同界面]   │  │
│ │ • 字库构建      │ │                                   │  │
│ │ • 文字搜索      │ │                                   │  │
│ │ • 取色器        │ │                                   │  │
│ │ • 设置          │ │                                   │  │
│ │                 │ │                                   │  │
│ └─────────────────┘ └───────────────────────────────────┘  │
├─────────────────────────────────────────────────────────────┤
│ 就绪 | CPU: 15% | 内存: 128MB | 最后操作: 截图完成        │
└─────────────────────────────────────────────────────────────┘
```

#### XAML结构设计
```xml
<Window x:Class="Zsr.TuseApp.Views.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:materialDesign="http://materialdesigninxaml.net/winfx/xaml/themes"
        Title="{Binding WindowTitle}" 
        Height="700" Width="1000"
        WindowStartupLocation="CenterScreen">
    
    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>  <!-- 菜单栏 -->
            <RowDefinition Height="Auto"/>  <!-- 工具栏 -->
            <RowDefinition Height="*"/>     <!-- 主内容区 -->
            <RowDefinition Height="Auto"/>  <!-- 状态栏 -->
        </Grid.RowDefinitions>
        
        <!-- 菜单栏 -->
        <Menu Grid.Row="0">
            <MenuItem Header="文件(_F)">
                <MenuItem Header="打开字库(_O)" Command="{Binding OpenFontCommand}"/>
                <MenuItem Header="保存配置(_S)" Command="{Binding SaveConfigCommand}"/>
                <Separator/>
                <MenuItem Header="退出(_X)" Command="{Binding ExitCommand}"/>
            </MenuItem>
            <!-- 其他菜单项... -->
        </Menu>
        
        <!-- 工具栏 -->
        <ToolBarTray Grid.Row="1">
            <ToolBar>
                <Button Content="截图" Command="{Binding ScreenCaptureCommand}"
                        Style="{StaticResource MaterialDesignRaisedButton}"/>
                <Button Content="字库" Command="{Binding FontBuilderCommand}"/>
                <Button Content="搜索" Command="{Binding TextSearchCommand}"/>
                <Button Content="设置" Command="{Binding SettingsCommand}"/>
            </ToolBar>
        </ToolBarTray>
        
        <!-- 主内容区 -->
        <Grid Grid.Row="2">
            <Grid.ColumnDefinitions>
                <ColumnDefinition Width="200"/>   <!-- 功能面板 -->
                <ColumnDefinition Width="5"/>     <!-- 分隔符 -->
                <ColumnDefinition Width="*"/>     <!-- 工作区 -->
            </Grid.ColumnDefinitions>
            
            <!-- 功能导航面板 -->
            <ListBox Grid.Column="0" SelectedItem="{Binding SelectedFunction}">
                <ListBoxItem Content="屏幕截图" Tag="ScreenCapture"/>
                <ListBoxItem Content="字库构建" Tag="FontBuilder"/>
                <ListBoxItem Content="文字搜索" Tag="TextSearch"/>
                <ListBoxItem Content="取色器" Tag="ColorPicker"/>
                <ListBoxItem Content="设置" Tag="Settings"/>
            </ListBox>
            
            <GridSplitter Grid.Column="1" Width="5" HorizontalAlignment="Stretch"/>
            
            <!-- 动态内容区 -->
            <ContentControl Grid.Column="2" Content="{Binding CurrentView}"/>
        </Grid>
        
        <!-- 状态栏 -->
        <StatusBar Grid.Row="3">
            <StatusBarItem Content="{Binding StatusText}"/>
            <StatusBarItem Content="|" />
            <StatusBarItem Content="{Binding CpuUsage, StringFormat='CPU: {0}%'}"/>
            <StatusBarItem Content="|" />
            <StatusBarItem Content="{Binding MemoryUsage, StringFormat='内存: {0}MB'}"/>
            <StatusBarItem Content="|" />
            <StatusBarItem Content="{Binding LastOperation, StringFormat='最后操作: {0}'}"/>
        </StatusBar>
    </Grid>
</Window>
```

### 2.2 屏幕截图控件 (ScreenCaptureControl)

#### 功能特性
- **全屏截图**：一键截取整个屏幕
- **区域截图**：拖拽选择截图区域
- **多显示器支持**：选择特定显示器截图
- **快捷键支持**：F1（全屏）、F2（区域）、F3（当前窗口）
- **截图预览**：实时预览截图效果
- **保存选项**：支持多种图片格式

#### 界面布局
```
┌─────────────────────────────────────────────────────────┐
│                    屏幕截图                             │
├─────────────────────────────────────────────────────────┤
│ 截图模式：                                              │
│ ○ 全屏截图 (F1)  ○ 区域截图 (F2)  ○ 当前窗口 (F3)    │
│                                                         │
│ 显示器选择：                                            │
│ [主显示器 ▼] [刷新显示器列表]                          │
│                                                         │
│ 延迟设置：                                              │
│ [3] 秒后开始截图                                        │
│                                                         │
│ 输出设置：                                              │
│ 保存格式：[PNG ▼]                                       │
│ 输出路径：[C:\Screenshots\] [浏览...]                   │
│                                                         │
│ ┌─────────────────────────────────────────────────────┐ │
│ │                  截图预览区域                       │ │
│ │                                                     │ │
│ │            [点击截图后在此显示预览]                 │ │
│ │                                                     │ │
│ │                                                     │ │
│ └─────────────────────────────────────────────────────┘ │
│                                                         │
│ [开始截图]  [保存图片]  [复制到剪贴板]  [清除]        │
└─────────────────────────────────────────────────────────┘
```

#### ViewModel设计
```csharp
public class ScreenCaptureViewModel : ViewModelBase
{
    private readonly IAutomationApplicationService _automationService;
    private readonly IDialogService _dialogService;
    private readonly IFileService _fileService;
    
    // 绑定属性
    public ObservableCollection<DisplayInfo> Displays { get; set; }
    public DisplayInfo SelectedDisplay { get; set; }
    public CaptureMode SelectedCaptureMode { get; set; }
    public int DelaySeconds { get; set; }
    public string OutputFormat { get; set; }
    public string OutputPath { get; set; }
    public BitmapSource PreviewImage { get; set; }
    public bool IsCapturing { get; set; }
    
    // 命令
    public ICommand StartCaptureCommand { get; }
    public ICommand SaveImageCommand { get; }
    public ICommand CopyToClipboardCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand RefreshDisplaysCommand { get; }
    public ICommand BrowsePathCommand { get; }
    
    // 快捷键处理
    public ICommand GlobalHotkeyCommand { get; }
    
    public ScreenCaptureViewModel(
        IAutomationApplicationService automationService,
        IDialogService dialogService,
        IFileService fileService)
    {
        _automationService = automationService;
        _dialogService = dialogService;
        _fileService = fileService;
        
        InitializeCommands();
        InitializeProperties();
        RegisterHotkeys();
    }
    
    private async Task StartCaptureAsync()
    {
        IsCapturing = true;
        
        try
        {
            // 延迟执行
            if (DelaySeconds > 0)
            {
                await Task.Delay(DelaySeconds * 1000);
            }
            
            // 根据模式执行截图
            byte[] imageData = SelectedCaptureMode switch
            {
                CaptureMode.FullScreen => await CaptureFullScreenAsync(),
                CaptureMode.Region => await CaptureRegionAsync(),
                CaptureMode.Window => await CaptureCurrentWindowAsync(),
                _ => throw new InvalidOperationException("未知的截图模式")
            };
            
            // 更新预览
            PreviewImage = ConvertToImageSource(imageData);
            
            // 自动保存（如果启用）
            if (AutoSave)
            {
                await SaveImageAsync(imageData);
            }
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("截图失败", ex.Message);
        }
        finally
        {
            IsCapturing = false;
        }
    }
}

public enum CaptureMode
{
    FullScreen,
    Region,
    Window
}

public class DisplayInfo
{
    public string Name { get; set; }
    public Rectangle Bounds { get; set; }
    public bool IsPrimary { get; set; }
}
```

### 2.3 字库构建控件 (FontBuilderControl)

#### 功能特性
- **图像加载**：支持拖拽和文件选择
- **字符切分**：自动或手动切分字符
- **字符标注**：为每个字符指定对应的文字
- **预处理选项**：二值化、降噪、尺寸标准化
- **预览功能**：实时预览切分效果
- **批量处理**：支持多个字库文件的批量构建

#### 界面布局
```
┌─────────────────────────────────────────────────────────┐
│                    字库构建                             │
├─────────────────────────────────────────────────────────┤
│ 源图像：                                                │
│ [选择图像文件...] 或 拖拽图像到此处                     │
│ ┌─────────────────────────────────────────────────────┐ │
│ │                   源图像预览                        │ │
│ │                                                     │ │
│ └─────────────────────────────────────────────────────┘ │
│                                                         │
│ 字符集设置：                                            │
│ [0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefg...]       │
│                                                         │
│ 处理选项：                                              │
│ ☑ 启用二值化     阈值：[128    ]                       │
│ ☑ 自动降噪      强度：[中等 ▼]                         │
│ ☑ 尺寸标准化    目标：[16×16 ▼]                        │
│                                                         │
│ 切分设置：                                              │
│ ○ 自动切分  ○ 手动切分  ○ 固定网格切分               │
│ 最小字符间距：[2] 像素                                  │
│                                                         │
│ ┌─────────────────────────────────────────────────────┐ │
│ │                字符切分预览区域                     │ │
│ │ [A] [B] [C] [D] [E] [F] [G] [H] [I] [J] [K] ...   │ │
│ └─────────────────────────────────────────────────────┘ │
│                                                         │
│ 输出设置：                                              │
│ 字库名称：[my_font.json]                                │
│ 保存路径：[C:\Fonts\] [浏览...]                         │
│                                                         │
│ [开始构建]  [预览效果]  [保存字库]  [导入字库]        │
│                                                         │
│ 进度：██████████████████████████ 100% (26/26)          │
└─────────────────────────────────────────────────────────┘
```

#### ViewModel设计
```csharp
public class FontBuilderViewModel : ViewModelBase
{
    private readonly IAutomationApplicationService _automationService;
    private readonly IDialogService _dialogService;
    private readonly IFileService _fileService;
    
    // 绑定属性
    public string SourceImagePath { get; set; }
    public BitmapSource SourceImage { get; set; }
    public string CharacterSet { get; set; }
    public bool EnableBinarization { get; set; }
    public int BinarizationThreshold { get; set; }
    public bool EnableNoiseReduction { get; set; }
    public NoiseReductionLevel NoiseReductionLevel { get; set; }
    public bool EnableSizeNormalization { get; set; }
    public Size TargetSize { get; set; }
    public SplitMode SelectedSplitMode { get; set; }
    public int MinCharacterSpacing { get; set; }
    public ObservableCollection<CharacterPreview> CharacterPreviews { get; set; }
    public string FontName { get; set; }
    public string OutputPath { get; set; }
    public double BuildProgress { get; set; }
    public string BuildStatus { get; set; }
    public bool IsBuildingInProgress { get; set; }
    
    // 命令
    public ICommand SelectImageCommand { get; }
    public ICommand StartBuildCommand { get; }
    public ICommand PreviewEffectCommand { get; }
    public ICommand SaveFontCommand { get; }
    public ICommand ImportFontCommand { get; }
    public ICommand BrowseOutputPathCommand { get; }
    
    // 拖拽支持
    public ICommand DropImageCommand { get; }
    
    public FontBuilderViewModel(
        IAutomationApplicationService automationService,
        IDialogService dialogService,
        IFileService fileService)
    {
        _automationService = automationService;
        _dialogService = dialogService;
        _fileService = fileService;
        
        InitializeCommands();
        InitializeDefaultSettings();
    }
    
    private async Task StartBuildAsync()
    {
        if (string.IsNullOrEmpty(SourceImagePath) || string.IsNullOrEmpty(CharacterSet))
        {
            await _dialogService.ShowWarningAsync("参数不完整", "请选择源图像并设置字符集");
            return;
        }
        
        IsBuildingInProgress = true;
        BuildProgress = 0;
        
        try
        {
            var buildRequest = new FontBuildRequestDto
            {
                ImagePath = SourceImagePath,
                CharacterSet = CharacterSet,
                OutputPath = Path.Combine(OutputPath, FontName),
                ProcessingOptions = new FontProcessingOptions
                {
                    EnableBinarization = EnableBinarization,
                    BinarizationThreshold = BinarizationThreshold,
                    EnableNoiseReduction = EnableNoiseReduction,
                    NoiseReductionLevel = NoiseReductionLevel,
                    EnableSizeNormalization = EnableSizeNormalization,
                    TargetSize = TargetSize,
                    SplitMode = SelectedSplitMode,
                    MinCharacterSpacing = MinCharacterSpacing
                }
            };
            
            // 使用Progress报告构建进度
            var progress = new Progress<FontBuildProgressDto>(p =>
            {
                BuildProgress = p.Percentage;
                BuildStatus = p.CurrentOperation;
            });
            
            var result = await _automationService.BuildFontLibraryAsync(buildRequest, progress);
            
            if (result.IsSuccess)
            {
                BuildStatus = "字库构建完成";
                await _dialogService.ShowSuccessAsync("构建完成", 
                    $"成功构建字库，包含 {result.CharacterCount} 个字符");
                
                // 更新字符预览
                await LoadCharacterPreviewsAsync(result.OutputPath);
            }
            else
            {
                await _dialogService.ShowErrorAsync("构建失败", result.ErrorMessage);
            }
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("构建异常", ex.Message);
        }
        finally
        {
            IsBuildingInProgress = false;
        }
    }
}

public class CharacterPreview
{
    public char Character { get; set; }
    public BitmapSource Image { get; set; }
    public bool IsSelected { get; set; }
    public string DisplayName => Character.ToString();
}

public enum SplitMode
{
    Automatic,
    Manual,
    FixedGrid
}

public enum NoiseReductionLevel
{
    Low,
    Medium,
    High
}
```

### 2.4 文字搜索控件 (TextSearchControl)

#### 功能特性
- **搜索区域设置**：可视化区域选择
- **多字符串搜索**：支持 "|" 分隔的多个搜索目标
- **实时搜索**：输入时实时搜索预览
- **颜色配置**：目标颜色和容差设置
- **相似度调节**：匹配相似度阈值设置
- **结果显示**：搜索结果的坐标和置信度显示
- **历史记录**：保存常用搜索配置

#### 界面布局
```
┌─────────────────────────────────────────────────────────┐
│                    文字搜索                             │
├─────────────────────────────────────────────────────────┤
│ 搜索区域：                                              │
│ X: [100 ] Y: [200 ] 宽度: [800 ] 高度: [600]          │
│ [选择区域] [全屏] [当前窗口] [上次区域]                 │
│                                                         │
│ 搜索目标：                                              │
│ [登录|Login|确定|OK] [历史 ▼]                          │
│                                                         │
│ 颜色设置：                                              │
│ 目标颜色：[#E6C89B] [取色] 容差：[30]                  │
│ 背景颜色：[#000000] [取色] (可选)                      │
│                                                         │
│ 匹配设置：                                              │
│ 相似度：[0.90] ████████████████████████████████ 90%    │
│ 匹配模式：○ 第一个匹配 ○ 最佳匹配 ○ 所有匹配          │
│                                                         │
│ 字库设置：                                              │
│ 当前字库：[my_game_font.json] [加载字库] [构建字库]    │
│ 字库状态：✓ 已加载 (包含 256 个字符)                  │
│                                                         │
│ ┌─────────────────────────────────────────────────────┐ │
│ │                  搜索结果显示                       │ │
│ │ 找到匹配项：                                        │ │
│ │ • "登录" 在 (245, 380) 置信度: 0.95              │ │
│ │ • "确定" 在 (340, 420) 置信度: 0.88              │ │
│ │                                                     │ │
│ │ [在屏幕上高亮显示] [复制坐标]                      │ │
│ └─────────────────────────────────────────────────────┘ │
│                                                         │
│ [开始搜索] [停止搜索] [实时搜索] [保存配置]            │
│                                                         │
│ 状态：搜索完成，用时 1.2 秒，找到 2 个匹配项           │
└─────────────────────────────────────────────────────────┘
```

#### ViewModel设计
```csharp
public class TextSearchViewModel : ViewModelBase
{
    private readonly IAutomationApplicationService _automationService;
    private readonly IDialogService _dialogService;
    private readonly IFileService _fileService;
    private Timer _realTimeSearchTimer;
    
    // 绑定属性
    public int SearchX { get; set; }
    public int SearchY { get; set; }
    public int SearchWidth { get; set; }
    public int SearchHeight { get; set; }
    public string SearchTargets { get; set; }
    public Color TargetColor { get; set; }
    public Color BackgroundColor { get; set; }
    public int ColorTolerance { get; set; }
    public double SimilarityThreshold { get; set; }
    public MatchMode SelectedMatchMode { get; set; }
    public string CurrentFontPath { get; set; }
    public string FontStatus { get; set; }
    public bool IsFontLoaded { get; set; }
    public ObservableCollection<SearchResultModel> SearchResults { get; set; }
    public bool IsSearching { get; set; }
    public bool IsRealTimeSearchEnabled { get; set; }
    public string StatusMessage { get; set; }
    
    // 历史记录
    public ObservableCollection<string> SearchHistory { get; set; }
    public ObservableCollection<SearchConfigModel> SavedConfigs { get; set; }
    
    // 命令
    public ICommand SelectRegionCommand { get; }
    public ICommand FullScreenCommand { get; }
    public ICommand CurrentWindowCommand { get; }
    public ICommand LastRegionCommand { get; }
    public ICommand PickColorCommand { get; }
    public ICommand LoadFontCommand { get; }
    public ICommand BuildFontCommand { get; }
    public ICommand StartSearchCommand { get; }
    public ICommand StopSearchCommand { get; }
    public ICommand ToggleRealTimeSearchCommand { get; }
    public ICommand SaveConfigCommand { get; }
    public ICommand HighlightResultCommand { get; }
    public ICommand CopyCoordinatesCommand { get; }
    
    public TextSearchViewModel(
        IAutomationApplicationService automationService,
        IDialogService dialogService,
        IFileService fileService)
    {
        _automationService = automationService;
        _dialogService = dialogService;
        _fileService = fileService;
        
        InitializeCommands();
        InitializeProperties();
        LoadSearchHistory();
        LoadSavedConfigs();
        
        // 监听属性变化，启用实时搜索
        PropertyChanged += OnPropertyChanged;
    }
    
    private async Task StartSearchAsync()
    {
        if (!IsFontLoaded)
        {
            await _dialogService.ShowWarningAsync("字库未加载", "请先加载或构建字库文件");
            return;
        }
        
        if (string.IsNullOrWhiteSpace(SearchTargets))
        {
            await _dialogService.ShowWarningAsync("搜索目标为空", "请输入要搜索的文字");
            return;
        }
        
        IsSearching = true;
        StatusMessage = "正在搜索...";
        
        try
        {
            var searchRequest = new SearchRequestDto
            {
                X = SearchX,
                Y = SearchY,
                Width = SearchWidth,
                Height = SearchHeight,
                Text = SearchTargets,
                ColorFormat = $"{TargetColor:X6}-{BackgroundColor:X6}",
                Similarity = SimilarityThreshold,
                FontPath = CurrentFontPath,
                MatchMode = SelectedMatchMode,
                ColorTolerance = ColorTolerance
            };
            
            var stopwatch = Stopwatch.StartNew();
            var results = await _automationService.SearchMultipleTextsAsync(searchRequest);
            stopwatch.Stop();
            
            // 更新搜索结果
            SearchResults.Clear();
            foreach (var result in results)
            {
                SearchResults.Add(new SearchResultModel
                {
                    Text = result.MatchedText,
                    X = result.X,
                    Y = result.Y,
                    Confidence = result.Confidence,
                    IsFound = result.IsFound
                });
            }
            
            // 更新状态
            int foundCount = SearchResults.Count(r => r.IsFound);
            StatusMessage = $"搜索完成，用时 {stopwatch.Elapsed.TotalSeconds:F1} 秒，找到 {foundCount} 个匹配项";
            
            // 添加到历史记录
            AddToHistory(SearchTargets);
            
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("搜索失败", ex.Message);
            StatusMessage = $"搜索失败：{ex.Message}";
        }
        finally
        {
            IsSearching = false;
        }
    }
    
    private async void OnPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        // 实时搜索逻辑
        if (IsRealTimeSearchEnabled && 
            (e.PropertyName == nameof(SearchTargets) || e.PropertyName == nameof(SimilarityThreshold)))
        {
            _realTimeSearchTimer?.Stop();
            _realTimeSearchTimer = new Timer(async _ => await StartSearchAsync(), null, 500, Timeout.Infinite);
        }
    }
}

public class SearchResultModel
{
    public string Text { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public double Confidence { get; set; }
    public bool IsFound { get; set; }
    public string DisplayText => $"\"{Text}\" 在 ({X}, {Y}) 置信度: {Confidence:F2}";
}

public class SearchConfigModel
{
    public string Name { get; set; }
    public string SearchTargets { get; set; }
    public Rectangle SearchArea { get; set; }
    public Color TargetColor { get; set; }
    public double SimilarityThreshold { get; set; }
    public string FontPath { get; set; }
}

public enum MatchMode
{
    FirstMatch,
    BestMatch,
    AllMatches
}
```

### 2.5 取色器控件 (ColorPickerControl)

#### 功能特性
- **屏幕取色**：点击屏幕任意位置获取颜色
- **颜色格式转换**：RGB、HEX、HSV等多种格式
- **放大镜功能**：鼠标周围区域的放大显示
- **颜色历史**：保存最近使用的颜色
- **快捷键支持**：F3启动取色器
- **颜色分析**：显示颜色的详细信息

#### 界面布局
```
┌─────────────────────────────────────────────────────────┐
│                      取色器                             │
├─────────────────────────────────────────────────────────┤
│ [启动取色器 (F3)] [停止取色] [十字光标模式]            │
│                                                         │
│ 当前颜色：                                              │
│ ┌──────┐ RGB: (230, 200, 155)                          │
│ │██████│ HEX: #E6C89B                                   │
│ │██████│ HSV: (39°, 33%, 90%)                          │
│ │██████│ Lab: (81, 5, 24)                              │
│ └──────┘                                                │
│                                                         │
│ 鼠标位置：(1245, 367)                                   │
│                                                         │
│ ┌─────────────────────────────────────────────────────┐ │
│ │                  放大镜视图                         │ │
│ │    ┌─┬─┬─┬─┬─┬─┬─┬─┬─┬─┬─┐                          │ │
│ │    │ │ │ │ │ │ │ │ │ │ │ │                          │ │
│ │    ├─┼─┼─┼─┼─┼─┼─┼─┼─┼─┼─┤                          │ │
│ │    │ │ │ │ │ │ │ │ │ │ │ │                          │ │
│ │    ├─┼─┼─┼─┼─┼─┼─┼─┼─┼─┼─┤                          │ │
│ │    │ │ │ │ │ │▓│ │ │ │ │ │  ← 当前像素              │ │
│ │    ├─┼─┼─┼─┼─┼─┼─┼─┼─┼─┼─┤                          │ │
│ │    │ │ │ │ │ │ │ │ │ │ │ │                          │ │
│ │    └─┴─┴─┴─┴─┴─┴─┴─┴─┴─┴─┘                          │ │
│ └─────────────────────────────────────────────────────┘ │
│                                                         │
│ 颜色历史：                                              │
│ [▓] [▓] [▓] [▓] [▓] [▓] [▓] [▓] [清空历史]              │
│                                                         │
│ 输出格式：                                              │
│ ○ 单色格式 (E6C89B)                                    │
│ ○ 双色格式 (E6C89B-000000)                            │
│ ○ RGB格式 (230,200,155)                                │
│                                                         │
│ [复制颜色值] [添加到收藏] [保存调色板]                  │
│                                                         │
│ 说明：按 ESC 退出取色，单击鼠标左键确定颜色             │
└─────────────────────────────────────────────────────────┘
```

#### ViewModel设计
```csharp
public class ColorPickerViewModel : ViewModelBase
{
    private readonly IScreenService _screenService;
    private readonly IDialogService _dialogService;
    private bool _isPickingColor;
    private Timer _updateTimer;
    private GlobalKeyboardHook _keyboardHook;
    
    // 绑定属性
    public Color CurrentColor { get; set; }
    public Point MousePosition { get; set; }
    public BitmapSource MagnifierView { get; set; }
    public ObservableCollection<Color> ColorHistory { get; set; }
    public ColorFormat SelectedColorFormat { get; set; }
    public string FormattedColor { get; set; }
    public bool IsPickingEnabled { get; set; }
    public bool IsCrosshairMode { get; set; }
    
    // RGB分量
    public byte RedValue => CurrentColor.R;
    public byte GreenValue => CurrentColor.G;
    public byte BlueValue => CurrentColor.B;
    
    // HSV值
    public double Hue { get; private set; }
    public double Saturation { get; private set; }
    public double Value { get; private set; }
    
    // Lab值
    public double LabL { get; private set; }
    public double LabA { get; private set; }
    public double LabB { get; private set; }
    
    // 命令
    public ICommand StartPickingCommand { get; }
    public ICommand StopPickingCommand { get; }
    public ICommand ToggleCrosshairCommand { get; }
    public ICommand CopyColorCommand { get; }
    public ICommand AddToFavoritesCommand { get; }
    public ICommand SavePaletteCommand { get; }
    public ICommand ClearHistoryCommand { get; }
    public ICommand SelectHistoryColorCommand { get; }
    
    public ColorPickerViewModel(IScreenService screenService, IDialogService dialogService)
    {
        _screenService = screenService;
        _dialogService = dialogService;
        
        InitializeCommands();
        InitializeProperties();
        SetupKeyboardHook();
    }
    
    private async Task StartPickingAsync()
    {
        IsPickingEnabled = true;
        _isPickingColor = true;
        
        // 隐藏主窗口
        Application.Current.MainWindow.WindowState = WindowState.Minimized;
        
        // 开始更新定时器
        _updateTimer = new Timer(UpdateColorInfo, null, 0, 50); // 50ms更新一次
        
        // 设置全局鼠标钩子
        SetupMouseHook();
        
        // 显示取色指示器
        ShowColorPickerOverlay();
    }
    
    private void UpdateColorInfo(object state)
    {
        if (!_isPickingColor) return;
        
        try
        {
            // 获取鼠标位置
            var position = System.Windows.Forms.Cursor.Position;
            MousePosition = new Point(position.X, position.Y);
            
            // 获取当前位置的颜色
            var color = _screenService.GetPixelColor(position.X, position.Y);
            CurrentColor = Color.FromArgb(color.A, color.R, color.G, color.B);
            
            // 更新放大镜视图
            UpdateMagnifierView(position);
            
            // 更新颜色格式
            UpdateFormattedColor();
            
            // 计算HSV和Lab值
            CalculateColorValues();
            
        }
        catch (Exception ex)
        {
            // 记录错误但不中断取色过程
            Debug.WriteLine($"取色更新出错: {ex.Message}");
        }
    }
    
    private void UpdateMagnifierView(System.Drawing.Point center)
    {
        const int magnifierSize = 11; // 11x11的放大镜
        const int pixelSize = 20;     // 每个像素显示为20x20的方块
        
        var bitmap = new WriteableBitmap(
            magnifierSize * pixelSize, 
            magnifierSize * pixelSize, 
            96, 96, PixelFormats.Bgr24, null);
        
        bitmap.Lock();
        
        unsafe
        {
            var backBuffer = (byte*)bitmap.BackBuffer.ToPointer();
            var stride = bitmap.BackBufferStride;
            
            for (int y = 0; y < magnifierSize; y++)
            {
                for (int x = 0; x < magnifierSize; x++)
                {
                    // 计算屏幕上的实际位置
                    int screenX = center.X - magnifierSize / 2 + x;
                    int screenY = center.Y - magnifierSize / 2 + y;
                    
                    var pixelColor = _screenService.GetPixelColor(screenX, screenY);
                    
                    // 在bitmap中填充对应的矩形区域
                    for (int py = 0; py < pixelSize; py++)
                    {
                        for (int px = 0; px < pixelSize; px++)
                        {
                            int bitmapX = x * pixelSize + px;
                            int bitmapY = y * pixelSize + py;
                            
                            if (bitmapX < bitmap.PixelWidth && bitmapY < bitmap.PixelHeight)
                            {
                                byte* pixel = backBuffer + bitmapY * stride + bitmapX * 3;
                                pixel[0] = pixelColor.B; // Blue
                                pixel[1] = pixelColor.G; // Green
                                pixel[2] = pixelColor.R; // Red
                            }
                        }
                    }
                    
                    // 在中心像素周围绘制边框
                    if (x == magnifierSize / 2 && y == magnifierSize / 2)
                    {
                        DrawPixelBorder(backBuffer, stride, x * pixelSize, y * pixelSize, pixelSize);
                    }
                }
            }
        }
        
        bitmap.AddDirtyRect(new Int32Rect(0, 0, bitmap.PixelWidth, bitmap.PixelHeight));
        bitmap.Unlock();
        
        MagnifierView = bitmap;
    }
    
    private void UpdateFormattedColor()
    {
        FormattedColor = SelectedColorFormat switch
        {
            ColorFormat.SingleHex => $"{CurrentColor.R:X2}{CurrentColor.G:X2}{CurrentColor.B:X2}",
            ColorFormat.DualHex => $"{CurrentColor.R:X2}{CurrentColor.G:X2}{CurrentColor.B:X2}-000000",
            ColorFormat.RGB => $"{CurrentColor.R},{CurrentColor.G},{CurrentColor.B}",
            ColorFormat.HSV => $"{Hue:F0}°,{Saturation:P0},{Value:P0}",
            _ => $"{CurrentColor.R:X2}{CurrentColor.G:X2}{CurrentColor.B:X2}"
        };
    }
    
    private void CalculateColorValues()
    {
        // RGB to HSV conversion
        var max = Math.Max(CurrentColor.R, Math.Max(CurrentColor.G, CurrentColor.B)) / 255.0;
        var min = Math.Min(CurrentColor.R, Math.Min(CurrentColor.G, CurrentColor.B)) / 255.0;
        var delta = max - min;
        
        Value = max;
        Saturation = max == 0 ? 0 : delta / max;
        
        if (delta == 0)
        {
            Hue = 0;
        }
        else if (max == CurrentColor.R / 255.0)
        {
            Hue = 60 * (((CurrentColor.G / 255.0 - CurrentColor.B / 255.0) / delta) % 6);
        }
        else if (max == CurrentColor.G / 255.0)
        {
            Hue = 60 * ((CurrentColor.B / 255.0 - CurrentColor.R / 255.0) / delta + 2);
        }
        else
        {
            Hue = 60 * ((CurrentColor.R / 255.0 - CurrentColor.G / 255.0) / delta + 4);
        }
        
        if (Hue < 0) Hue += 360;
        
        // RGB to Lab conversion (simplified)
        // 这里可以实现更精确的Lab转换
        LabL = 0.299 * CurrentColor.R + 0.587 * CurrentColor.G + 0.114 * CurrentColor.B;
        LabA = 0.5 * (CurrentColor.R - CurrentColor.G);
        LabB = 0.25 * (2 * CurrentColor.B - CurrentColor.R - CurrentColor.G);
    }
    
    private void ConfirmColor()
    {
        // 添加到历史记录
        if (!ColorHistory.Contains(CurrentColor))
        {
            ColorHistory.Insert(0, CurrentColor);
            if (ColorHistory.Count > 20)
            {
                ColorHistory.RemoveAt(ColorHistory.Count - 1);
            }
        }
        
        StopPicking();
    }
    
    private void StopPicking()
    {
        _isPickingColor = false;
        IsPickingEnabled = false;
        
        _updateTimer?.Dispose();
        _updateTimer = null;
        
        RemoveMouseHook();
        HideColorPickerOverlay();
        
        // 恢复主窗口
        Application.Current.MainWindow.WindowState = WindowState.Normal;
        Application.Current.MainWindow.Activate();
    }
}

public enum ColorFormat
{
    SingleHex,
    DualHex,
    RGB,
    HSV
}
```

## 3. 对话框和工具窗口设计

### 3.1 区域选择对话框 (RegionSelectorDialog)

#### 功能特性
- **全屏覆盖**：在所有屏幕上显示半透明遮罩
- **拖拽选择**：鼠标拖拽选择矩形区域
- **精确调节**：键盘方向键微调区域
- **预设区域**：常用区域尺寸快速选择
- **实时信息**：显示当前区域的坐标和尺寸

#### 实现设计
```csharp
public partial class RegionSelectorDialog : Window
{
    private bool _isSelecting;
    private Point _startPoint;
    private Rectangle _selectedRegion;
    private readonly List<Window> _overlayWindows = new List<Window>();
    
    public Rectangle SelectedRegion => _selectedRegion;
    
    public RegionSelectorDialog()
    {
        InitializeComponent();
        SetupFullScreenOverlay();
        ShowInTaskbar = false;
        WindowStyle = WindowStyle.None;
        AllowsTransparency = true;
        Background = new SolidColorBrush(Color.FromArgb(80, 0, 0, 0));
        WindowState = WindowState.Maximized;
        Topmost = true;
    }
    
    private void SetupFullScreenOverlay()
    {
        // 为每个显示器创建覆盖窗口
        foreach (var screen in System.Windows.Forms.Screen.AllScreens)
        {
            var overlay = new Window
            {
                WindowStyle = WindowStyle.None,
                AllowsTransparency = true,
                Background = new SolidColorBrush(Color.FromArgb(80, 0, 0, 0)),
                ShowInTaskbar = false,
                Topmost = true,
                Left = screen.Bounds.X,
                Top = screen.Bounds.Y,
                Width = screen.Bounds.Width,
                Height = screen.Bounds.Height
            };
            
            overlay.MouseDown += OnMouseDown;
            overlay.MouseMove += OnMouseMove;
            overlay.MouseUp += OnMouseUp;
            overlay.KeyDown += OnKeyDown;
            
            _overlayWindows.Add(overlay);
        }
    }
    
    private void OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left)
        {
            _isSelecting = true;
            _startPoint = e.GetPosition(null);
            CaptureMouse();
        }
    }
    
    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (_isSelecting)
        {
            var currentPoint = e.GetPosition(null);
            UpdateSelection(_startPoint, currentPoint);
        }
    }
    
    private void OnMouseUp(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left && _isSelecting)
        {
            _isSelecting = false;
            ReleaseMouseCapture();
            
            var currentPoint = e.GetPosition(null);
            FinalizeSelection(_startPoint, currentPoint);
            
            DialogResult = true;
            Close();
        }
    }
    
    private void UpdateSelection(Point start, Point current)
    {
        var rect = new Rectangle(
            (int)Math.Min(start.X, current.X),
            (int)Math.Min(start.Y, current.Y),
            (int)Math.Abs(current.X - start.X),
            (int)Math.Abs(current.Y - start.Y)
        );
        
        _selectedRegion = rect;
        
        // 更新可视化选择框
        UpdateSelectionVisual(rect);
    }
}
```

### 3.2 设置对话框 (SettingsDialog)

#### 界面设计
```xml
<Window x:Class="Zsr.TuseApp.Views.Dialogs.SettingsDialog"
        Title="设置" Height="500" Width="700"
        WindowStartupLocation="CenterOwner">
    <TabControl>
        <!-- 常规设置 -->
        <TabItem Header="常规">
            <ScrollViewer>
                <StackPanel Margin="20">
                    <GroupBox Header="界面设置" Margin="0,0,0,20">
                        <StackPanel>
                            <CheckBox Content="启动时显示主界面" IsChecked="{Binding ShowOnStartup}"/>
                            <CheckBox Content="最小化到系统托盘" IsChecked="{Binding MinimizeToTray}"/>
                            <CheckBox Content="启用深色主题" IsChecked="{Binding EnableDarkTheme}"/>
                            <StackPanel Orientation="Horizontal" Margin="0,10,0,0">
                                <Label Content="界面语言："/>
                                <ComboBox SelectedItem="{Binding SelectedLanguage}" Width="120">
                                    <ComboBoxItem Content="简体中文"/>
                                    <ComboBoxItem Content="English"/>
                                </ComboBox>
                            </StackPanel>
                        </StackPanel>
                    </GroupBox>
                    
                    <GroupBox Header="性能设置" Margin="0,0,0,20">
                        <StackPanel>
                            <StackPanel Orientation="Horizontal">
                                <Label Content="图像处理线程数："/>
                                <Slider Value="{Binding ProcessingThreads}" Minimum="1" Maximum="8" Width="200"/>
                                <Label Content="{Binding ProcessingThreads}"/>
                            </StackPanel>
                            <CheckBox Content="启用硬件加速" IsChecked="{Binding EnableHardwareAcceleration}"/>
                            <CheckBox Content="自动内存管理" IsChecked="{Binding EnableAutoMemoryManagement}"/>
                        </StackPanel>
                    </GroupBox>
                </StackPanel>
            </ScrollViewer>
        </TabItem>
        
        <!-- 快捷键设置 -->
        <TabItem Header="快捷键">
            <ScrollViewer>
                <StackPanel Margin="20">
                    <DataGrid ItemsSource="{Binding HotkeySettings}" AutoGenerateColumns="False">
                        <DataGrid.Columns>
                            <DataGridTextColumn Header="功能" Binding="{Binding Function}" IsReadOnly="True"/>
                            <DataGridTextColumn Header="快捷键" Binding="{Binding Hotkey}"/>
                            <DataGridTextColumn Header="说明" Binding="{Binding Description}" IsReadOnly="True"/>
                        </DataGrid.Columns>
                    </DataGrid>
                </StackPanel>
            </ScrollViewer>
        </TabItem>
        
        <!-- 搜索设置 -->
        <TabItem Header="搜索">
            <ScrollViewer>
                <StackPanel Margin="20">
                    <GroupBox Header="默认搜索参数">
                        <StackPanel>
                            <StackPanel Orientation="Horizontal">
                                <Label Content="默认相似度："/>
                                <Slider Value="{Binding DefaultSimilarity}" Minimum="0.1" Maximum="1.0" Width="200"/>
                                <Label Content="{Binding DefaultSimilarity, StringFormat=F2}"/>
                            </StackPanel>
                            <StackPanel Orientation="Horizontal">
                                <Label Content="默认颜色容差："/>
                                <Slider Value="{Binding DefaultColorTolerance}" Minimum="0" Maximum="100" Width="200"/>
                                <Label Content="{Binding DefaultColorTolerance}"/>
                            </StackPanel>
                            <CheckBox Content="启用实时搜索" IsChecked="{Binding EnableRealTimeSearch}"/>
                            <CheckBox Content="搜索结果自动高亮" IsChecked="{Binding AutoHighlightResults}"/>
                        </StackPanel>
                    </GroupBox>
                </StackPanel>
            </ScrollViewer>
        </TabItem>
        
        <!-- 高级设置 -->
        <TabItem Header="高级">
            <ScrollViewer>
                <StackPanel Margin="20">
                    <GroupBox Header="调试选项">
                        <StackPanel>
                            <CheckBox Content="启用详细日志" IsChecked="{Binding EnableVerboseLogging}"/>
                            <CheckBox Content="保存中间处理结果" IsChecked="{Binding SaveIntermediateResults}"/>
                            <StackPanel Orientation="Horizontal">
                                <Label Content="日志保存路径："/>
                                <TextBox Text="{Binding LogPath}" Width="300"/>
                                <Button Content="浏览..." Command="{Binding BrowseLogPathCommand}"/>
                            </StackPanel>
                        </StackPanel>
                    </GroupBox>
                </StackPanel>
            </ScrollViewer>
        </TabItem>
    </TabControl>
</Window>
```

## 4. 自定义控件设计

### 4.1 图像预览控件 (ImagePreviewControl)

#### 功能特性
- **缩放功能**：鼠标滚轮缩放，支持适应窗口和实际大小
- **拖拽平移**：鼠标拖拽平移图像
- **标注功能**：在图像上绘制矩形、圆形、文字等标注
- **测量功能**：测量距离和角度
- **导出功能**：导出带标注的图像

```csharp
public class ImagePreviewControl : UserControl
{
    // 依赖属性
    public static readonly DependencyProperty SourceProperty =
        DependencyProperty.Register(nameof(Source), typeof(BitmapSource), typeof(ImagePreviewControl));
    
    public static readonly DependencyProperty ZoomFactorProperty =
        DependencyProperty.Register(nameof(ZoomFactor), typeof(double), typeof(ImagePreviewControl), 
            new PropertyMetadata(1.0));
    
    public BitmapSource Source
    {
        get => (BitmapSource)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }
    
    public double ZoomFactor
    {
        get => (double)GetValue(ZoomFactorProperty);
        set => SetValue(ZoomFactorProperty, value);
    }
    
    // 事件
    public event EventHandler<ImageClickEventArgs> ImageClicked;
    public event EventHandler<RegionSelectedEventArgs> RegionSelected;
    
    private Canvas _canvas;
    private Image _image;
    private ScaleTransform _scaleTransform;
    private TranslateTransform _translateTransform;
    private bool _isDragging;
    private Point _lastMousePosition;
    private List<AnnotationBase> _annotations = new List<AnnotationBase>();
    
    public ImagePreviewControl()
    {
        InitializeComponent();
        SetupTransforms();
        SetupEventHandlers();
    }
    
    private void SetupTransforms()
    {
        _scaleTransform = new ScaleTransform();
        _translateTransform = new TranslateTransform();
        
        var transformGroup = new TransformGroup();
        transformGroup.Children.Add(_scaleTransform);
        transformGroup.Children.Add(_translateTransform);
        
        RenderTransform = transformGroup;
    }
    
    protected override void OnMouseWheel(MouseWheelEventArgs e)
    {
        base.OnMouseWheel(e);
        
        var scaleFactor = e.Delta > 0 ? 1.1 : 0.9;
        var newZoom = ZoomFactor * scaleFactor;
        
        // 限制缩放范围
        newZoom = Math.Max(0.1, Math.Min(10.0, newZoom));
        
        ZoomFactor = newZoom;
        _scaleTransform.ScaleX = _scaleTransform.ScaleY = newZoom;
    }
    
    protected override void OnMouseDown(MouseButtonEventArgs e)
    {
        base.OnMouseDown(e);
        
        if (e.ChangedButton == MouseButton.Left)
        {
            _isDragging = true;
            _lastMousePosition = e.GetPosition(this);
            CaptureMouse();
        }
        else if (e.ChangedButton == MouseButton.Right)
        {
            ShowContextMenu(e.GetPosition(this));
        }
    }
    
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        
        if (_isDragging)
        {
            var currentPosition = e.GetPosition(this);
            var deltaX = currentPosition.X - _lastMousePosition.X;
            var deltaY = currentPosition.Y - _lastMousePosition.Y;
            
            _translateTransform.X += deltaX;
            _translateTransform.Y += deltaY;
            
            _lastMousePosition = currentPosition;
        }
    }
    
    protected override void OnMouseUp(MouseButtonEventArgs e)
    {
        base.OnMouseUp(e);
        
        if (e.ChangedButton == MouseButton.Left)
        {
            _isDragging = false;
            ReleaseMouseCapture();
            
            // 触发点击事件
            var imagePosition = TransformToImageCoordinates(e.GetPosition(this));
            ImageClicked?.Invoke(this, new ImageClickEventArgs(imagePosition));
        }
    }
    
    public void FitToWindow()
    {
        if (Source == null) return;
        
        var scaleX = ActualWidth / Source.PixelWidth;
        var scaleY = ActualHeight / Source.PixelHeight;
        var scale = Math.Min(scaleX, scaleY);
        
        ZoomFactor = scale;
        _scaleTransform.ScaleX = _scaleTransform.ScaleY = scale;
        _translateTransform.X = _translateTransform.Y = 0;
    }
    
    public void ZoomToActualSize()
    {
        ZoomFactor = 1.0;
        _scaleTransform.ScaleX = _scaleTransform.ScaleY = 1.0;
        _translateTransform.X = _translateTransform.Y = 0;
    }
    
    public void AddAnnotation(AnnotationBase annotation)
    {
        _annotations.Add(annotation);
        InvalidateVisual();
    }
    
    public void ClearAnnotations()
    {
        _annotations.Clear();
        InvalidateVisual();
    }
}

public class ImageClickEventArgs : EventArgs
{
    public Point Position { get; }
    
    public ImageClickEventArgs(Point position)
    {
        Position = position;
    }
}

public class RegionSelectedEventArgs : EventArgs
{
    public Rectangle Region { get; }
    
    public RegionSelectedEventArgs(Rectangle region)
    {
        Region = region;
    }
}

public abstract class AnnotationBase
{
    public abstract void Draw(DrawingContext context);
}

public class RectangleAnnotation : AnnotationBase
{
    public Rectangle Bounds { get; set; }
    public Brush Stroke { get; set; }
    public double StrokeThickness { get; set; } = 2.0;
    
    public override void Draw(DrawingContext context)
    {
        var rect = new Rect(Bounds.X, Bounds.Y, Bounds.Width, Bounds.Height);
        context.DrawRectangle(null, new Pen(Stroke, StrokeThickness), rect);
    }
}
```

### 4.2 进度指示控件 (ProgressIndicatorControl)

#### 功能特性
- **多种样式**：环形进度、条形进度、点状进度
- **动画效果**：平滑的进度变化动画
- **自定义主题**：支持不同的颜色和大小
- **状态显示**：显示当前操作状态和进度文字

```csharp
public class ProgressIndicatorControl : UserControl
{
    public static readonly DependencyProperty ProgressProperty =
        DependencyProperty.Register(nameof(Progress), typeof(double), typeof(ProgressIndicatorControl),
            new PropertyMetadata(0.0, OnProgressChanged));
    
    public static readonly DependencyProperty StatusTextProperty =
        DependencyProperty.Register(nameof(StatusText), typeof(string), typeof(ProgressIndicatorControl));
    
    public static readonly DependencyProperty ProgressStyleProperty =
        DependencyProperty.Register(nameof(ProgressStyle), typeof(ProgressStyle), typeof(ProgressIndicatorControl),
            new PropertyMetadata(ProgressStyle.Circular));
    
    public double Progress
    {
        get => (double)GetValue(ProgressProperty);
        set => SetValue(ProgressProperty, value);
    }
    
    public string StatusText
    {
        get => (string)GetValue(StatusTextProperty);
        set => SetValue(StatusTextProperty, value);
    }
    
    public ProgressStyle ProgressStyle
    {
        get => (ProgressStyle)GetValue(ProgressStyleProperty);
        set => SetValue(ProgressStyleProperty, value);
    }
    
    private static void OnProgressChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ProgressIndicatorControl control)
        {
            control.AnimateProgress((double)e.OldValue, (double)e.NewValue);
        }
    }
    
    private void AnimateProgress(double fromValue, double toValue)
    {
        var animation = new DoubleAnimation
        {
            From = fromValue,
            To = toValue,
            Duration = TimeSpan.FromMilliseconds(300),
            EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
        };
        
        BeginAnimation(ProgressProperty, animation);
    }
}

public enum ProgressStyle
{
    Circular,
    Linear,
    Dots
}
```

## 5. 主题和样式设计

### 5.1 Material Design 主题集成

#### 主题配置
```xml
<!-- App.xaml -->
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <!-- Material Design -->
            <materialDesign:BundledTheme BaseTheme="Light" PrimaryColor="DeepPurple" SecondaryColor="Lime" />
            <ResourceDictionary Source="pack://application:,,,/MaterialDesignThemes.Wpf;component/Themes/MaterialDesignTheme.Defaults.xaml" />
            
            <!-- 自定义样式 -->
            <ResourceDictionary Source="Resources/Styles/ButtonStyles.xaml" />
            <ResourceDictionary Source="Resources/Styles/TextBoxStyles.xaml" />
            <ResourceDictionary Source="Resources/Styles/ControlStyles.xaml" />
        </ResourceDictionary.MergedDictionaries>
        
        <!-- 全局颜色定义 -->
        <SolidColorBrush x:Key="PrimaryBrush" Color="#673AB7"/>
        <SolidColorBrush x:Key="AccentBrush" Color="#CDDC39"/>
        <SolidColorBrush x:Key="BackgroundBrush" Color="#FAFAFA"/>
        <SolidColorBrush x:Key="SurfaceBrush" Color="#FFFFFF"/>
        <SolidColorBrush x:Key="ErrorBrush" Color="#F44336"/>
        <SolidColorBrush x:Key="WarningBrush" Color="#FF9800"/>
        <SolidColorBrush x:Key="SuccessBrush" Color="#4CAF50"/>
        
        <!-- 全局字体定义 -->
        <FontFamily x:Key="PrimaryFontFamily">Microsoft YaHei UI</FontFamily>
        <FontFamily x:Key="MonospaceFontFamily">Consolas</FontFamily>
    </ResourceDictionary>
</Application.Resources>
```

#### 自定义按钮样式
```xml
<!-- Resources/Styles/ButtonStyles.xaml -->
<ResourceDictionary xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
    
    <!-- 主要操作按钮 -->
    <Style x:Key="PrimaryButtonStyle" TargetType="Button" BasedOn="{StaticResource MaterialDesignRaisedButton}">
        <Setter Property="Background" Value="{StaticResource PrimaryBrush}"/>
        <Setter Property="Foreground" Value="White"/>
        <Setter Property="Padding" Value="24,8"/>
        <Setter Property="FontWeight" Value="Medium"/>
        <Setter Property="FontSize" Value="14"/>
        <Setter Property="Height" Value="36"/>
        <Setter Property="Effect">
            <Setter.Value>
                <DropShadowEffect Color="Black" Direction="270" ShadowDepth="2" Opacity="0.3" BlurRadius="4"/>
            </Setter.Value>
        </Setter>
    </Style>
    
    <!-- 次要操作按钮 -->
    <Style x:Key="SecondaryButtonStyle" TargetType="Button" BasedOn="{StaticResource MaterialDesignOutlinedButton}">
        <Setter Property="BorderBrush" Value="{StaticResource PrimaryBrush}"/>
        <Setter Property="Foreground" Value="{StaticResource PrimaryBrush}"/>
        <Setter Property="Padding" Value="24,8"/>
        <Setter Property="FontSize" Value="14"/>
        <Setter Property="Height" Value="36"/>
    </Style>
    
    <!-- 图标按钮 -->
    <Style x:Key="IconButtonStyle" TargetType="Button" BasedOn="{StaticResource MaterialDesignIconButton}">
        <Setter Property="Width" Value="40"/>
        <Setter Property="Height" Value="40"/>
        <Setter Property="Foreground" Value="{StaticResource PrimaryBrush}"/>
    </Style>
    
    <!-- 危险操作按钮 -->
    <Style x:Key="DangerButtonStyle" TargetType="Button" BasedOn="{StaticResource MaterialDesignRaisedButton}">
        <Setter Property="Background" Value="{StaticResource ErrorBrush}"/>
        <Setter Property="Foreground" Value="White"/>
        <Setter Property="Padding" Value="24,8"/>
        <Setter Property="FontSize" Value="14"/>
        <Setter Property="Height" Value="36"/>
    </Style>
</ResourceDictionary>
```

### 5.2 深色主题支持

#### 主题切换服务
```csharp
public interface IThemeService
{
    bool IsDarkTheme { get; }
    void SetTheme(bool isDarkTheme);
    event EventHandler<ThemeChangedEventArgs> ThemeChanged;
}

public class ThemeService : IThemeService
{
    private readonly IConfigurationService _configService;
    
    public bool IsDarkTheme { get; private set; }
    
    public event EventHandler<ThemeChangedEventArgs> ThemeChanged;
    
    public ThemeService(IConfigurationService configService)
    {
        _configService = configService;
        IsDarkTheme = _configService.GetValue<bool>("UI.EnableDarkTheme", false);
        ApplyTheme();
    }
    
    public void SetTheme(bool isDarkTheme)
    {
        if (IsDarkTheme == isDarkTheme) return;
        
        IsDarkTheme = isDarkTheme;
        _configService.SetValue("UI.EnableDarkTheme", isDarkTheme);
        ApplyTheme();
        
        ThemeChanged?.Invoke(this, new ThemeChangedEventArgs(isDarkTheme));
    }
    
    private void ApplyTheme()
    {
        var paletteHelper = new PaletteHelper();
        var theme = paletteHelper.GetTheme();
        
        theme.SetBaseTheme(IsDarkTheme ? Theme.Dark : Theme.Light);
        paletteHelper.SetTheme(theme);
        
        // 更新自定义资源
        var app = Application.Current;
        if (IsDarkTheme)
        {
            app.Resources["BackgroundBrush"] = new SolidColorBrush(Color.FromRgb(0x12, 0x12, 0x12));
            app.Resources["SurfaceBrush"] = new SolidColorBrush(Color.FromRgb(0x1E, 0x1E, 0x1E));
        }
        else
        {
            app.Resources["BackgroundBrush"] = new SolidColorBrush(Color.FromRgb(0xFA, 0xFA, 0xFA));
            app.Resources["SurfaceBrush"] = new SolidColorBrush(Color.FromRgb(0xFF, 0xFF, 0xFF));
        }
    }
}

public class ThemeChangedEventArgs : EventArgs
{
    public bool IsDarkTheme { get; }
    
    public ThemeChangedEventArgs(bool isDarkTheme)
    {
        IsDarkTheme = isDarkTheme;
    }
}
```

### 5.3 响应式布局设计

#### 自适应容器控件
```csharp
public class ResponsiveContainer : Panel
{
    public static readonly DependencyProperty BreakpointsProperty =
        DependencyProperty.Register(nameof(Breakpoints), typeof(ResponsiveBreakpoints), 
            typeof(ResponsiveContainer));
    
    public ResponsiveBreakpoints Breakpoints
    {
        get => (ResponsiveBreakpoints)GetValue(BreakpointsProperty);
        set => SetValue(BreakpointsProperty, value);
    }
    
    protected override Size MeasureOverride(Size availableSize)
    {
        var currentBreakpoint = GetCurrentBreakpoint(availableSize.Width);
        
        foreach (UIElement child in Children)
        {
            var responsiveProperties = GetResponsiveProperties(child, currentBreakpoint);
            child.Measure(responsiveProperties.AvailableSize);
        }
        
        return availableSize;
    }
    
    protected override Size ArrangeOverride(Size finalSize)
    {
        var currentBreakpoint = GetCurrentBreakpoint(finalSize.Width);
        
        foreach (UIElement child in Children)
        {
            var responsiveProperties = GetResponsiveProperties(child, currentBreakpoint);
            child.Arrange(responsiveProperties.FinalRect);
        }
        
        return finalSize;
    }
    
    private ResponsiveBreakpoint GetCurrentBreakpoint(double width)
    {
        if (width >= Breakpoints.XLarge) return ResponsiveBreakpoint.XLarge;
        if (width >= Breakpoints.Large) return ResponsiveBreakpoint.Large;
        if (width >= Breakpoints.Medium) return ResponsiveBreakpoint.Medium;
        if (width >= Breakpoints.Small) return ResponsiveBreakpoint.Small;
        return ResponsiveBreakpoint.XSmall;
    }
}

public class ResponsiveBreakpoints
{
    public double XSmall { get; set; } = 0;
    public double Small { get; set; } = 600;
    public double Medium { get; set; } = 960;
    public double Large { get; set; } = 1280;
    public double XLarge { get; set; } = 1920;
}

public enum ResponsiveBreakpoint
{
    XSmall,
    Small,
    Medium,
    Large,
    XLarge
}
```

## 6. 性能优化和用户体验

### 6.1 虚拟化和延迟加载

#### 图像列表虚拟化
```csharp
public class VirtualizedImageList : VirtualizingPanel, IScrollInfo
{
    private readonly Dictionary<int, UIElement> _realizedItems = new Dictionary<int, UIElement>();
    private Size _extent = new Size(0, 0);
    private Size _viewport = new Size(0, 0);
    private Point _offset = new Point(0, 0);
    private ScrollViewer _scrollOwner;
    
    public ObservableCollection<ImageItem> ItemsSource { get; set; }
    
    protected override Size MeasureOverride(Size availableSize)
    {
        if (ItemsSource == null || ItemsSource.Count == 0)
            return new Size(0, 0);
        
        _viewport = availableSize;
        
        // 计算可见项的范围
        var itemHeight = 100; // 假设每个图像项高度为100
        var firstVisibleIndex = (int)Math.Floor(_offset.Y / itemHeight);
        var lastVisibleIndex = Math.Min(ItemsSource.Count - 1, 
            (int)Math.Ceiling((_offset.Y + _viewport.Height) / itemHeight));
        
        // 清理不可见的已实现项
        var toRemove = _realizedItems.Keys.Where(i => i < firstVisibleIndex || i > lastVisibleIndex).ToList();
        foreach (var index in toRemove)
        {
            RemoveInternalChildRange(Children.IndexOf(_realizedItems[index]), 1);
            _realizedItems.Remove(index);
        }
        
        // 实现可见项
        for (int i = firstVisibleIndex; i <= lastVisibleIndex; i++)
        {
            if (!_realizedItems.ContainsKey(i))
            {
                var container = CreateItemContainer(ItemsSource[i]);
                _realizedItems[i] = container;
                AddInternalChild(container);
            }
            
            _realizedItems[i].Measure(new Size(_viewport.Width, itemHeight));
        }
        
        // 计算总范围
        _extent = new Size(_viewport.Width, ItemsSource.Count * itemHeight);
        
        return _viewport;
    }
    
    protected override Size ArrangeOverride(Size finalSize)
    {
        var itemHeight = 100;
        
        foreach (var kvp in _realizedItems)
        {
            var index = kvp.Key;
            var container = kvp.Value;
            var y = index * itemHeight - _offset.Y;
            
            container.Arrange(new Rect(0, y, finalSize.Width, itemHeight));
        }
        
        return finalSize;
    }
    
    private UIElement CreateItemContainer(ImageItem item)
    {
        var container = new Border
        {
            Background = Brushes.White,
            BorderBrush = Brushes.LightGray,
            BorderThickness = new Thickness(1),
            Margin = new Thickness(2)
        };
        
        var stackPanel = new StackPanel { Orientation = Orientation.Horizontal };
        
        // 延迟加载图像
        var image = new Image
        {
            Width = 80,
            Height = 80,
            Stretch = Stretch.Uniform
        };
        
        // 使用异步加载避免UI阻塞
        _ = LoadImageAsync(image, item.ImagePath);
        
        var textBlock = new TextBlock
        {
            Text = item.Name,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(10, 0, 0, 0)
        };
        
        stackPanel.Children.Add(image);
        stackPanel.Children.Add(textBlock);
        container.Child = stackPanel;
        
        return container;
    }
    
    private async Task LoadImageAsync(Image imageControl, string imagePath)
    {
        try
        {
            using var stream = new FileStream(imagePath, FileMode.Open, FileAccess.Read);
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.DecodePixelWidth = 80; // 缩小解码尺寸以节省内存
            bitmap.StreamSource = stream;
            bitmap.EndInit();
            bitmap.Freeze(); // 允许跨线程访问
            
            imageControl.Source = bitmap;
        }
        catch (Exception ex)
        {
            // 显示错误占位图
            imageControl.Source = CreateErrorPlaceholder();
        }
    }
    
    // IScrollInfo 实现
    public bool CanVerticallyScroll { get; set; } = true;
    public bool CanHorizontallyScroll { get; set; } = false;
    public double ExtentHeight => _extent.Height;
    public double ExtentWidth => _extent.Width;
    public double ViewportHeight => _viewport.Height;
    public double ViewportWidth => _viewport.Width;
    public double VerticalOffset => _offset.Y;
    public double HorizontalOffset => _offset.X;
    
    public ScrollViewer ScrollOwner
    {
        get => _scrollOwner;
        set => _scrollOwner = value;
    }
    
    public void SetVerticalOffset(double offset)
    {
        offset = Math.Max(0, Math.Min(offset, ExtentHeight - ViewportHeight));
        if (Math.Abs(_offset.Y - offset) > 1e-6)
        {
            _offset.Y = offset;
            InvalidateMeasure();
            ScrollOwner?.InvalidateScrollInfo();
        }
    }
    
    public void LineUp() => SetVerticalOffset(VerticalOffset - 16);
    public void LineDown() => SetVerticalOffset(VerticalOffset + 16);
    public void PageUp() => SetVerticalOffset(VerticalOffset - ViewportHeight);
    public void PageDown() => SetVerticalOffset(VerticalOffset + ViewportHeight);
    
    public void MouseWheelUp() => SetVerticalOffset(VerticalOffset - 48);
    public void MouseWheelDown() => SetVerticalOffset(VerticalOffset + 48);
    
    // 其他 IScrollInfo 方法的实现...
}

public class ImageItem
{
    public string Name { get; set; }
    public string ImagePath { get; set; }
    public DateTime CreatedTime { get; set; }
    public long FileSize { get; set; }
}
```

### 6.2 异步操作和进度反馈

#### 异步操作管理器
```csharp
public interface IAsyncOperationManager
{
    Task<T> ExecuteAsync<T>(string operationName, Func<IProgress<ProgressInfo>, CancellationToken, Task<T>> operation);
    void CancelAllOperations();
    event EventHandler<OperationStatusChangedEventArgs> OperationStatusChanged;
}

public class AsyncOperationManager : IAsyncOperationManager
{
    private readonly ConcurrentDictionary<string, CancellationTokenSource> _operations = 
        new ConcurrentDictionary<string, CancellationTokenSource>();
    
    public event EventHandler<OperationStatusChangedEventArgs> OperationStatusChanged;
    
    public async Task<T> ExecuteAsync<T>(string operationName, 
        Func<IProgress<ProgressInfo>, CancellationToken, Task<T>> operation)
    {
        var cts = new CancellationTokenSource();
        
        if (!_operations.TryAdd(operationName, cts))
        {
            throw new InvalidOperationException($"Operation '{operationName}' is already running");
        }
        
        var progress = new Progress<ProgressInfo>(info =>
        {
            OperationStatusChanged?.Invoke(this, new OperationStatusChangedEventArgs
            {
                OperationName = operationName,
                Status = OperationStatus.Running,
                Progress = info
            });
        });
        
        try
        {
            OperationStatusChanged?.Invoke(this, new OperationStatusChangedEventArgs
            {
                OperationName = operationName,
                Status = OperationStatus.Started,
                Progress = new ProgressInfo { Percentage = 0, Message = "开始操作..." }
            });
            
            var result = await operation(progress, cts.Token);
            
            OperationStatusChanged?.Invoke(this, new OperationStatusChangedEventArgs
            {
                OperationName = operationName,
                Status = OperationStatus.Completed,
                Progress = new ProgressInfo { Percentage = 100, Message = "操作完成" }
            });
            
            return result;
        }
        catch (OperationCanceledException)
        {
            OperationStatusChanged?.Invoke(this, new OperationStatusChangedEventArgs
            {
                OperationName = operationName,
                Status = OperationStatus.Cancelled,
                Progress = new ProgressInfo { Percentage = 0, Message = "操作已取消" }
            });
            throw;
        }
        catch (Exception ex)
        {
            OperationStatusChanged?.Invoke(this, new OperationStatusChangedEventArgs
            {
                OperationName = operationName,
                Status = OperationStatus.Failed,
                Progress = new ProgressInfo { Percentage = 0, Message = $"操作失败: {ex.Message}" }
            });
            throw;
        }
        finally
        {
            _operations.TryRemove(operationName, out _);
        }
    }
    
    public void CancelAllOperations()
    {
        foreach (var cts in _operations.Values)
        {
            cts.Cancel();
        }
    }
}

public class ProgressInfo
{
    public double Percentage { get; set; }
    public string Message { get; set; }
    public object UserState { get; set; }
}

public class OperationStatusChangedEventArgs : EventArgs
{
    public string OperationName { get; set; }
    public OperationStatus Status { get; set; }
    public ProgressInfo Progress { get; set; }
}

public enum OperationStatus
{
    Started,
    Running,
    Completed,
    Failed,
    Cancelled
}
```

### 6.3 缓存和内存管理

#### 图像缓存管理器
```csharp
public interface IImageCacheManager
{
    Task<BitmapSource> GetImageAsync(string imagePath);
    void ClearCache();
    void SetCacheSize(long maxSizeInBytes);
}

public class ImageCacheManager : IImageCacheManager, IDisposable
{
    private readonly ConcurrentDictionary<string, WeakReference<BitmapSource>> _cache = 
        new ConcurrentDictionary<string, WeakReference<BitmapSource>>();
    
    private readonly ConcurrentDictionary<string, long> _cacheSizes = 
        new ConcurrentDictionary<string, long>();
    
    private readonly Timer _cleanupTimer;
    private long _maxCacheSize = 100 * 1024 * 1024; // 100MB
    private long _currentCacheSize = 0;
    
    public ImageCacheManager()
    {
        // 每分钟清理一次过期的弱引用
        _cleanupTimer = new Timer(CleanupExpiredReferences, null, 
            TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(1));
    }
    
    public async Task<BitmapSource> GetImageAsync(string imagePath)
    {
        // 检查缓存
        if (_cache.TryGetValue(imagePath, out var weakRef) && 
            weakRef.TryGetTarget(out var cachedImage))
        {
            return cachedImage;
        }
        
        // 从磁盘加载
        var image = await LoadImageFromDiskAsync(imagePath);
        
        // 添加到缓存
        var imageSize = EstimateImageSize(image);
        
        // 检查缓存大小限制
        if (_currentCacheSize + imageSize > _maxCacheSize)
        {
            EvictOldEntries(imageSize);
        }
        
        _cache.TryAdd(imagePath, new WeakReference<BitmapSource>(image));
        _cacheSizes.TryAdd(imagePath, imageSize);
        Interlocked.Add(ref _currentCacheSize, imageSize);
        
        return image;
    }
    
    private async Task<BitmapSource> LoadImageFromDiskAsync(string imagePath)
    {
        return await Task.Run(() =>
        {
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.UriSource = new Uri(imagePath, UriKind.RelativeOrAbsolute);
                bitmap.EndInit();
                bitmap.Freeze(); // 使其可以跨线程访问
                return bitmap;
            }
            catch (Exception ex)
            {
                // 返回错误占位图
                return CreateErrorPlaceholder();
            }
        });
    }
    
    private long EstimateImageSize(BitmapSource image)
    {
        // 估算图像在内存中的大小
        var bytesPerPixel = (image.Format.BitsPerPixel + 7) / 8;
        return image.PixelWidth * image.PixelHeight * bytesPerPixel;
    }
    
    private void EvictOldEntries(long requiredSpace)
    {
        var keysToRemove = new List<string>();
        long spaceFreed = 0;
        
        foreach (var kvp in _cache)
        {
            if (!kvp.Value.TryGetTarget(out _))
            {
                keysToRemove.Add(kvp.Key);
                if (_cacheSizes.TryRemove(kvp.Key, out var size))
                {
                    spaceFreed += size;
                }
            }
            
            if (spaceFreed >= requiredSpace)
                break;
        }
        
        // 移除过期的条目
        foreach (var key in keysToRemove)
        {
            _cache.TryRemove(key, out _);
        }
        
        Interlocked.Add(ref _currentCacheSize, -spaceFreed);
    }
    
    private void CleanupExpiredReferences(object state)
    {
        var keysToRemove = new List<string>();
        long spaceFreed = 0;
        
        foreach (var kvp in _cache)
        {
            if (!kvp.Value.TryGetTarget(out _))
            {
                keysToRemove.Add(kvp.Key);
                if (_cacheSizes.TryRemove(kvp.Key, out var size))
                {
                    spaceFreed += size;
                }
            }
        }
        
        foreach (var key in keysToRemove)
        {
            _cache.TryRemove(key, out _);
        }
        
        Interlocked.Add(ref _currentCacheSize, -spaceFreed);
    }
    
    public void ClearCache()
    {
        _cache.Clear();
        _cacheSizes.Clear();
        Interlocked.Exchange(ref _currentCacheSize, 0);
    }
    
    public void SetCacheSize(long maxSizeInBytes)
    {
        _maxCacheSize = maxSizeInBytes;
        
        // 如果当前缓存超出新的限制，立即清理
        if (_currentCacheSize > _maxCacheSize)
        {
            EvictOldEntries(_currentCacheSize - _maxCacheSize);
        }
    }
    
    public void Dispose()
    {
        _cleanupTimer?.Dispose();
        ClearCache();
    }
}
```

## 7. 总结

### 7.1 设计亮点

1. **现代化架构**：采用MVVM模式和依赖注入，实现了良好的关注点分离
2. **用户体验优先**：Material Design风格、响应式布局、流畅动画
3. **高性能实现**：虚拟化列表、图像缓存、异步操作管理
4. **可测试性**：Interface-based设计，便于单元测试和UI自动化测试
5. **可扩展性**：模块化组件设计，便于后续功能扩展

### 7.2 技术栈总结

- **UI框架**：WPF + Material Design In XAML
- **架构模式**：MVVM + 依赖注入
- **异步处理**：async/await + Progress报告
- **性能优化**：虚拟化、缓存、弱引用
- **主题支持**：动态主题切换、深色模式
- **响应式设计**：自适应布局、多DPI支持

### 7.3 后续扩展方向

1. **插件系统**：支持第三方插件扩展功能
2. **云端同步**：配置和字库的云端备份同步
3. **移动端支持**：使用MAUI扩展到移动平台
4. **AI集成**：集成OCR和图像识别AI服务
5. **脚本支持**：内置脚本引擎，支持自动化脚本编写

这套UI设计方案为Zsr.Tuse项目提供了完整的现代化界面解决方案，既保持了功能的完整性，又提供了优秀的用户体验和良好的可维护性。