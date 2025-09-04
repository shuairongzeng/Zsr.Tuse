# WPF UI TDD 开发指导文档

## 文档概述

本文档基于UI设计方案，采用TDD（测试驱动开发）方法论，为Zsr.Tuse项目的WPF界面开发提供完整的指导方案。遵循红-绿-重构循环，确保界面质量和可维护性。

## 项目背景

- **目标**：为现有的分层架构添加现代化WPF界面
- **架构**：MVVM模式 + Material Design + 依赖注入
- **测试策略**：UI单元测试 + 集成测试 + 用户验收测试
- **开发方法**：TDD驱动的渐进式开发

## TDD 开发原则

### 核心循环：红-绿-重构

1. **红（Red）**：编写失败的测试，定义期望的UI行为
2. **绿（Green）**：实现最小功能代码使测试通过
3. **重构（Refactor）**：优化代码结构，保持测试通过

### UI TDD 特殊考虑

- **视觉验证**：自动化UI测试 + 手动视觉检查
- **用户交互**：模拟鼠标、键盘事件测试
- **数据绑定**：验证ViewModel与View的双向绑定
- **异步操作**：测试UI响应和进度反馈

---

## 阶段一：基础架构（TDD实施）

### 任务1：创建WPF应用程序基础结构

#### 1.1 测试先行（Red阶段）

```csharp
// tests/Zsr.Tuse.UI.Tests/ApplicationTests.cs
[Test]
public void Application_Should_StartSuccessfully()
{
    // Arrange & Act
    var app = new App();
    app.InitializeComponent();
    
    // Assert
    app.Should().NotBeNull();
    app.Resources.Should().NotBeNull();
}

[Test]
public void MainWindow_Should_LoadWithCorrectTitle()
{
    // Arrange
    var mainWindow = new MainWindow();
    
    // Act
    mainWindow.InitializeComponent();
    
    // Assert
    mainWindow.Title.Should().Be("Zsr.Tuse 屏幕自动化工具");
    mainWindow.Height.Should().Be(700);
    mainWindow.Width.Should().Be(1000);
    mainWindow.WindowStartupLocation.Should().Be(WindowStartupLocation.CenterScreen);
}

[Test]
public void App_Should_RegisterRequiredServices()
{
    // Arrange
    var serviceCollection = new ServiceCollection();
    var app = new App();
    
    // Act
    app.ConfigureServices(serviceCollection);
    var serviceProvider = serviceCollection.BuildServiceProvider();
    
    // Assert
    serviceProvider.GetService<IDialogService>().Should().NotBeNull();
    serviceProvider.GetService<IThemeService>().Should().NotBeNull();
    serviceProvider.GetService<MainWindowViewModel>().Should().NotBeNull();
}
```

#### 1.2 最小实现（Green阶段）

```csharp
// src/Zsr.Tuse.UI/App.xaml
<Application x:Class="Zsr.Tuse.UI.App"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             StartupUri="Views/MainWindow.xaml">
</Application>

// src/Zsr.Tuse.UI/App.xaml.cs
public partial class App : Application
{
    private ServiceProvider _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        var serviceCollection = new ServiceCollection();
        ConfigureServices(serviceCollection);
        _serviceProvider = serviceCollection.BuildServiceProvider();

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();

        base.OnStartup(e);
    }

    public void ConfigureServices(ServiceCollection services)
    {
        // 注册UI服务
        services.AddUIServices();
        
        // 注册窗口和ViewModel
        services.AddTransient<MainWindow>();
        services.AddTransient<MainWindowViewModel>();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}

// src/Zsr.Tuse.UI/Views/MainWindow.xaml
<Window x:Class="Zsr.Tuse.UI.Views.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Zsr.Tuse 屏幕自动化工具"
        Height="700" Width="1000"
        WindowStartupLocation="CenterScreen">
    <Grid>
        <!-- 基础布局将在后续任务中实现 -->
        <TextBlock Text="Hello WPF!" HorizontalAlignment="Center" VerticalAlignment="Center"/>
    </Grid>
</Window>
```

#### 1.3 重构改进（Refactor阶段）

```csharp
// 添加启动时的依赖注入配置验证
[Test]
public void App_Should_ValidateServiceConfiguration()
{
    // Arrange
    var serviceCollection = new ServiceCollection();
    var app = new App();
    
    // Act
    app.ConfigureServices(serviceCollection);
    var serviceProvider = serviceCollection.BuildServiceProvider();
    
    // Assert - 验证所有必需服务都已注册
    var requiredServices = new[]
    {
        typeof(IDialogService),
        typeof(IThemeService),
        typeof(MainWindowViewModel),
        typeof(IAutomationApplicationService)
    };
    
    foreach (var serviceType in requiredServices)
    {
        serviceProvider.GetService(serviceType).Should().NotBeNull($"{serviceType.Name} should be registered");
    }
}
```

### 任务2：配置Material Design主题和依赖注入容器

#### 2.1 测试先行（Red阶段）

```csharp
// tests/Zsr.Tuse.UI.Tests/ThemeTests.cs
[Test]
public void App_Should_LoadMaterialDesignTheme()
{
    // Arrange & Act
    var app = new App();
    app.InitializeComponent();
    
    // Assert
    var themeResource = app.Resources.MergedDictionaries
        .FirstOrDefault(d => d.Source?.ToString().Contains("MaterialDesign") == true);
    themeResource.Should().NotBeNull("Material Design theme should be loaded");
}

[Test]
public void ThemeService_Should_InitializeWithDefaultTheme()
{
    // Arrange
    var mockConfig = new Mock<IConfigurationService>();
    mockConfig.Setup(x => x.GetValue<bool>("UI.EnableDarkTheme", false)).Returns(false);
    
    // Act
    var themeService = new ThemeService(mockConfig.Object);
    
    // Assert
    themeService.IsDarkTheme.Should().BeFalse();
}

[Test]
public void ThemeService_Should_SwitchThemeSuccessfully()
{
    // Arrange
    var mockConfig = new Mock<IConfigurationService>();
    var themeService = new ThemeService(mockConfig.Object);
    var themeChanged = false;
    themeService.ThemeChanged += (s, e) => themeChanged = true;
    
    // Act
    themeService.SetTheme(true);
    
    // Assert
    themeService.IsDarkTheme.Should().BeTrue();
    themeChanged.Should().BeTrue("ThemeChanged event should be raised");
    mockConfig.Verify(x => x.SetValue("UI.EnableDarkTheme", true), Times.Once);
}
```

#### 2.2 最小实现（Green阶段）

```xml
<!-- src/Zsr.Tuse.UI/App.xaml -->
<Application.Resources>
    <ResourceDictionary>
        <ResourceDictionary.MergedDictionaries>
            <!-- Material Design -->
            <materialDesign:BundledTheme BaseTheme="Light" PrimaryColor="DeepPurple" SecondaryColor="Lime" />
            <ResourceDictionary Source="pack://application:,,,/MaterialDesignThemes.Wpf;component/Themes/MaterialDesignTheme.Defaults.xaml" />
            
            <!-- 自定义样式（稍后实现） -->
        </ResourceDictionary.MergedDictionaries>
        
        <!-- 全局颜色定义 -->
        <SolidColorBrush x:Key="PrimaryBrush" Color="#673AB7"/>
        <SolidColorBrush x:Key="AccentBrush" Color="#CDDC39"/>
        <SolidColorBrush x:Key="BackgroundBrush" Color="#FAFAFA"/>
    </ResourceDictionary>
</Application.Resources>
```

```csharp
// src/Zsr.Tuse.UI/Services/ThemeService.cs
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
    }
}
```

### 任务3：实现主窗口布局

#### 3.1 测试先行（Red阶段）

```csharp
// tests/Zsr.Tuse.UI.Tests/MainWindowTests.cs
[Test]
public void MainWindow_Should_HaveCorrectLayout()
{
    // Arrange
    var mockViewModel = new Mock<MainWindowViewModel>();
    var mainWindow = new MainWindow { DataContext = mockViewModel.Object };
    
    // Act
    mainWindow.InitializeComponent();
    
    // Assert
    var grid = mainWindow.Content as Grid;
    grid.Should().NotBeNull();
    grid.RowDefinitions.Count.Should().Be(4, "Should have menu, toolbar, content, statusbar rows");
    
    var menu = grid.Children.OfType<Menu>().FirstOrDefault();
    menu.Should().NotBeNull("Should contain main menu");
    
    var toolBar = grid.Children.OfType<ToolBarTray>().FirstOrDefault();
    toolBar.Should().NotBeNull("Should contain toolbar");
    
    var statusBar = grid.Children.OfType<StatusBar>().FirstOrDefault();
    statusBar.Should().NotBeNull("Should contain status bar");
}

[Test]
public void MainWindow_Should_BindToViewModel()
{
    // Arrange
    var mockViewModel = new Mock<MainWindowViewModel>();
    mockViewModel.Setup(x => x.WindowTitle).Returns("Test Title");
    mockViewModel.Setup(x => x.StatusText).Returns("Ready");
    
    // Act
    var mainWindow = new MainWindow { DataContext = mockViewModel.Object };
    mainWindow.InitializeComponent();
    
    // Assert
    mainWindow.Title.Should().Be("Test Title");
    var statusBar = mainWindow.FindName("StatusBar") as StatusBar;
    var statusText = statusBar?.Items[0] as StatusBarItem;
    statusText?.Content.ToString().Should().Be("Ready");
}

[Test]
public void NavigationPanel_Should_ShowFunctionList()
{
    // Arrange
    var mockViewModel = new Mock<MainWindowViewModel>();
    var functions = new ObservableCollection<FunctionItem>
    {
        new FunctionItem { Name = "屏幕截图", Tag = "ScreenCapture" },
        new FunctionItem { Name = "字库构建", Tag = "FontBuilder" }
    };
    mockViewModel.Setup(x => x.Functions).Returns(functions);
    
    var mainWindow = new MainWindow { DataContext = mockViewModel.Object };
    
    // Act
    mainWindow.InitializeComponent();
    
    // Assert
    var functionList = mainWindow.FindName("FunctionList") as ListBox;
    functionList.Should().NotBeNull();
    functionList.Items.Count.Should().Be(2);
}
```

#### 3.2 最小实现（Green阶段）

```xml
<!-- src/Zsr.Tuse.UI/Views/MainWindow.xaml -->
<Window x:Class="Zsr.Tuse.UI.Views.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:materialDesign="http://materialdesigninxaml.net/winfx/xaml/themes"
        Title="{Binding WindowTitle, FallbackValue='Zsr.Tuse 屏幕自动化工具'}" 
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
        <Menu Grid.Row="0" x:Name="MainMenu">
            <MenuItem Header="文件(_F)">
                <MenuItem Header="打开字库(_O)" Command="{Binding OpenFontCommand}"/>
                <MenuItem Header="保存配置(_S)" Command="{Binding SaveConfigCommand}"/>
                <Separator/>
                <MenuItem Header="退出(_X)" Command="{Binding ExitCommand}"/>
            </MenuItem>
            <MenuItem Header="工具(_T)">
                <MenuItem Header="屏幕截图(_S)" Command="{Binding ScreenCaptureCommand}"/>
                <MenuItem Header="字库构建(_F)" Command="{Binding FontBuilderCommand}"/>
                <MenuItem Header="文字搜索(_T)" Command="{Binding TextSearchCommand}"/>
            </MenuItem>
            <MenuItem Header="帮助(_H)">
                <MenuItem Header="关于(_A)" Command="{Binding AboutCommand}"/>
            </MenuItem>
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
            <ListBox Grid.Column="0" x:Name="FunctionList" 
                     ItemsSource="{Binding Functions}"
                     SelectedItem="{Binding SelectedFunction}">
                <ListBox.ItemTemplate>
                    <DataTemplate>
                        <TextBlock Text="{Binding Name}" Margin="10,5"/>
                    </DataTemplate>
                </ListBox.ItemTemplate>
            </ListBox>
            
            <GridSplitter Grid.Column="1" Width="5" HorizontalAlignment="Stretch"/>
            
            <!-- 动态内容区 -->
            <ContentControl Grid.Column="2" Content="{Binding CurrentView}"/>
        </Grid>
        
        <!-- 状态栏 -->
        <StatusBar Grid.Row="3" x:Name="StatusBar">
            <StatusBarItem Content="{Binding StatusText, FallbackValue='就绪'}"/>
            <StatusBarItem Content="|" />
            <StatusBarItem Content="{Binding CpuUsage, StringFormat='CPU: {0}%', FallbackValue='CPU: 0%'}"/>
            <StatusBarItem Content="|" />
            <StatusBarItem Content="{Binding MemoryUsage, StringFormat='内存: {0}MB', FallbackValue='内存: 0MB'}"/>
        </StatusBar>
    </Grid>
</Window>
```

```csharp
// src/Zsr.Tuse.UI/ViewModels/MainWindowViewModel.cs - 基础实现
public class MainWindowViewModel : ViewModelBase
{
    public string WindowTitle { get; set; } = "Zsr.Tuse 屏幕自动化工具";
    public string StatusText { get; set; } = "就绪";
    public double CpuUsage { get; set; } = 0;
    public double MemoryUsage { get; set; } = 0;
    
    public ObservableCollection<FunctionItem> Functions { get; set; }
    public FunctionItem SelectedFunction { get; set; }
    public object CurrentView { get; set; }
    
    // 命令
    public ICommand ScreenCaptureCommand { get; }
    public ICommand FontBuilderCommand { get; }
    public ICommand TextSearchCommand { get; }
    public ICommand SettingsCommand { get; }
    public ICommand ExitCommand { get; }
    
    public MainWindowViewModel()
    {
        InitializeFunctions();
        InitializeCommands();
    }
    
    private void InitializeFunctions()
    {
        Functions = new ObservableCollection<FunctionItem>
        {
            new FunctionItem { Name = "屏幕截图", Tag = "ScreenCapture" },
            new FunctionItem { Name = "字库构建", Tag = "FontBuilder" },
            new FunctionItem { Name = "文字搜索", Tag = "TextSearch" },
            new FunctionItem { Name = "取色器", Tag = "ColorPicker" },
            new FunctionItem { Name = "设置", Tag = "Settings" }
        };
    }
    
    private void InitializeCommands()
    {
        ScreenCaptureCommand = new RelayCommand(ExecuteScreenCapture);
        FontBuilderCommand = new RelayCommand(ExecuteFontBuilder);
        TextSearchCommand = new RelayCommand(ExecuteTextSearch);
        SettingsCommand = new RelayCommand(ExecuteSettings);
        ExitCommand = new RelayCommand(ExecuteExit);
    }
    
    private void ExecuteScreenCapture() { /* 待实现 */ }
    private void ExecuteFontBuilder() { /* 待实现 */ }
    private void ExecuteTextSearch() { /* 待实现 */ }
    private void ExecuteSettings() { /* 待实现 */ }
    private void ExecuteExit() => Application.Current.Shutdown();
}

public class FunctionItem
{
    public string Name { get; set; }
    public string Tag { get; set; }
}
```

---

## 阶段二：核心控件开发（TDD实施）

### 任务4：创建屏幕截图控件

#### 4.1 测试先行（Red阶段）

```csharp
// tests/Zsr.Tuse.UI.Tests/Controls/ScreenCaptureControlTests.cs
[Test]
public void ScreenCaptureControl_Should_InitializeWithDefaultSettings()
{
    // Arrange & Act
    var control = new ScreenCaptureControl();
    
    // Assert
    control.Should().NotBeNull();
    var viewModel = control.DataContext as ScreenCaptureViewModel;
    viewModel.Should().NotBeNull();
    viewModel.DelaySeconds.Should().Be(3);
    viewModel.SelectedCaptureMode.Should().Be(CaptureMode.FullScreen);
    viewModel.OutputFormat.Should().Be("PNG");
}

[Test]
public void ScreenCaptureControl_Should_ShowCaptureModesCorrectly()
{
    // Arrange
    var control = new ScreenCaptureControl();
    
    // Act
    control.InitializeComponent();
    
    // Assert
    var fullScreenRadio = control.FindName("FullScreenRadio") as RadioButton;
    var regionRadio = control.FindName("RegionRadio") as RadioButton;
    var windowRadio = control.FindName("WindowRadio") as RadioButton;
    
    fullScreenRadio.Should().NotBeNull();
    regionRadio.Should().NotBeNull();
    windowRadio.Should().NotBeNull();
    
    fullScreenRadio.IsChecked.Should().BeTrue("FullScreen should be default");
}

[Test]
public void ScreenCaptureViewModel_Should_ExecuteCaptureCommand()
{
    // Arrange
    var mockAutomationService = new Mock<IAutomationApplicationService>();
    var mockDialogService = new Mock<IDialogService>();
    var mockFileService = new Mock<IFileService>();
    
    var viewModel = new ScreenCaptureViewModel(
        mockAutomationService.Object, 
        mockDialogService.Object, 
        mockFileService.Object);
    
    // Act
    viewModel.StartCaptureCommand.CanExecute(null).Should().BeTrue();
    
    // Assert - Command should be available
    viewModel.StartCaptureCommand.Should().NotBeNull();
}

[Test]
public async Task ScreenCaptureViewModel_Should_CaptureScreenSuccessfully()
{
    // Arrange
    var mockAutomationService = new Mock<IAutomationApplicationService>();
    var testImageData = new byte[] { 0x89, 0x50, 0x4E, 0x47 }; // PNG header
    
    mockAutomationService
        .Setup(x => x.CaptureScreenAsync(It.IsAny<CaptureRequestDto>()))
        .ReturnsAsync(OperationResult<byte[]>.Success(testImageData));
    
    var viewModel = new ScreenCaptureViewModel(
        mockAutomationService.Object, 
        Mock.Of<IDialogService>(), 
        Mock.Of<IFileService>());
    
    // Act
    await viewModel.StartCaptureAsync();
    
    // Assert
    viewModel.PreviewImage.Should().NotBeNull("Preview image should be set after capture");
    mockAutomationService.Verify(x => x.CaptureScreenAsync(It.IsAny<CaptureRequestDto>()), Times.Once);
}
```

#### 4.2 最小实现（Green阶段）

```xml
<!-- src/Zsr.Tuse.UI/Controls/ScreenCaptureControl.xaml -->
<UserControl x:Class="Zsr.Tuse.UI.Controls.ScreenCaptureControl"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:materialDesign="http://materialdesigninxaml.net/winfx/xaml/themes">
    
    <ScrollViewer>
        <StackPanel Margin="20">
            <!-- 截图模式选择 -->
            <GroupBox Header="截图模式" Margin="0,0,0,20">
                <StackPanel Orientation="Horizontal">
                    <RadioButton x:Name="FullScreenRadio" 
                                 Content="全屏截图 (F1)" 
                                 IsChecked="{Binding IsFullScreenMode}"
                                 Margin="0,0,20,0"/>
                    <RadioButton x:Name="RegionRadio" 
                                 Content="区域截图 (F2)" 
                                 IsChecked="{Binding IsRegionMode}"
                                 Margin="0,0,20,0"/>
                    <RadioButton x:Name="WindowRadio" 
                                 Content="当前窗口 (F3)" 
                                 IsChecked="{Binding IsWindowMode}"/>
                </StackPanel>
            </GroupBox>
            
            <!-- 显示器选择 -->
            <GroupBox Header="显示器选择" Margin="0,0,0,20">
                <StackPanel Orientation="Horizontal">
                    <ComboBox ItemsSource="{Binding Displays}"
                              SelectedItem="{Binding SelectedDisplay}"
                              DisplayMemberPath="Name"
                              Width="200"/>
                    <Button Content="刷新显示器列表" 
                            Command="{Binding RefreshDisplaysCommand}"
                            Margin="10,0,0,0"/>
                </StackPanel>
            </GroupBox>
            
            <!-- 延迟设置 -->
            <GroupBox Header="延迟设置" Margin="0,0,0,20">
                <StackPanel Orientation="Horizontal">
                    <TextBox Text="{Binding DelaySeconds}" Width="50"/>
                    <TextBlock Text="秒后开始截图" Margin="10,0,0,0" VerticalAlignment="Center"/>
                </StackPanel>
            </GroupBox>
            
            <!-- 输出设置 -->
            <GroupBox Header="输出设置" Margin="0,0,0,20">
                <StackPanel>
                    <StackPanel Orientation="Horizontal" Margin="0,0,0,10">
                        <TextBlock Text="保存格式：" VerticalAlignment="Center"/>
                        <ComboBox SelectedItem="{Binding OutputFormat}" Width="100" Margin="10,0,0,0">
                            <ComboBoxItem Content="PNG"/>
                            <ComboBoxItem Content="JPG"/>
                            <ComboBoxItem Content="BMP"/>
                        </ComboBox>
                    </StackPanel>
                    <StackPanel Orientation="Horizontal">
                        <TextBlock Text="输出路径：" VerticalAlignment="Center"/>
                        <TextBox Text="{Binding OutputPath}" Width="300" Margin="10,0,10,0"/>
                        <Button Content="浏览..." Command="{Binding BrowsePathCommand}"/>
                    </StackPanel>
                </StackPanel>
            </GroupBox>
            
            <!-- 截图预览区域 -->
            <GroupBox Header="截图预览" Margin="0,0,0,20">
                <Border Height="200" Background="LightGray">
                    <Image Source="{Binding PreviewImage}" 
                           Stretch="Uniform"
                           HorizontalAlignment="Center"
                           VerticalAlignment="Center"/>
                </Border>
            </GroupBox>
            
            <!-- 操作按钮 -->
            <StackPanel Orientation="Horizontal" HorizontalAlignment="Center">
                <Button Content="开始截图" 
                        Command="{Binding StartCaptureCommand}"
                        Style="{StaticResource MaterialDesignRaisedButton}"
                        Margin="0,0,10,0"/>
                <Button Content="保存图片" 
                        Command="{Binding SaveImageCommand}"
                        IsEnabled="{Binding HasPreviewImage}"
                        Margin="0,0,10,0"/>
                <Button Content="复制到剪贴板" 
                        Command="{Binding CopyToClipboardCommand}"
                        IsEnabled="{Binding HasPreviewImage}"
                        Margin="0,0,10,0"/>
                <Button Content="清除" 
                        Command="{Binding ClearCommand}"/>
            </StackPanel>
            
            <!-- 进度指示 -->
            <ProgressBar IsIndeterminate="{Binding IsCapturing}" 
                         Margin="0,20,0,0"
                         Visibility="{Binding IsCapturing, Converter={StaticResource BoolToVisibilityConverter}}"/>
        </StackPanel>
    </ScrollViewer>
</UserControl>
```

```csharp
// src/Zsr.Tuse.UI/Controls/ScreenCaptureControl.xaml.cs
public partial class ScreenCaptureControl : UserControl
{
    public ScreenCaptureControl()
    {
        InitializeComponent();
        
        // 如果没有通过依赖注入设置DataContext，创建默认ViewModel
        if (DataContext == null)
        {
            // 在实际应用中，这应该通过依赖注入获取
            DataContext = new ScreenCaptureViewModel(
                Mock.Of<IAutomationApplicationService>(),
                Mock.Of<IDialogService>(),
                Mock.Of<IFileService>());
        }
    }
}

// src/Zsr.Tuse.UI/ViewModels/ScreenCaptureViewModel.cs - 基础实现
public class ScreenCaptureViewModel : ViewModelBase
{
    private readonly IAutomationApplicationService _automationService;
    private readonly IDialogService _dialogService;
    private readonly IFileService _fileService;
    
    // 绑定属性
    public ObservableCollection<DisplayInfo> Displays { get; set; }
    public DisplayInfo SelectedDisplay { get; set; }
    public int DelaySeconds { get; set; } = 3;
    public string OutputFormat { get; set; } = "PNG";
    public string OutputPath { get; set; } = @"C:\Screenshots\";
    public BitmapSource PreviewImage { get; set; }
    public bool IsCapturing { get; set; }
    public bool HasPreviewImage => PreviewImage != null;
    
    // 截图模式属性
    public bool IsFullScreenMode { get; set; } = true;
    public bool IsRegionMode { get; set; }
    public bool IsWindowMode { get; set; }
    
    // 命令
    public ICommand StartCaptureCommand { get; }
    public ICommand SaveImageCommand { get; }
    public ICommand CopyToClipboardCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand RefreshDisplaysCommand { get; }
    public ICommand BrowsePathCommand { get; }
    
    public ScreenCaptureViewModel(
        IAutomationApplicationService automationService,
        IDialogService dialogService,
        IFileService fileService)
    {
        _automationService = automationService;
        _dialogService = dialogService;
        _fileService = fileService;
        
        InitializeCommands();
        InitializeDisplays();
    }
    
    private void InitializeCommands()
    {
        StartCaptureCommand = new RelayCommand(async () => await StartCaptureAsync());
        SaveImageCommand = new RelayCommand(async () => await SaveImageAsync(), () => HasPreviewImage);
        CopyToClipboardCommand = new RelayCommand(CopyToClipboard, () => HasPreviewImage);
        ClearCommand = new RelayCommand(ClearPreview);
        RefreshDisplaysCommand = new RelayCommand(RefreshDisplays);
        BrowsePathCommand = new RelayCommand(BrowsePath);
    }
    
    public async Task StartCaptureAsync()
    {
        IsCapturing = true;
        
        try
        {
            if (DelaySeconds > 0)
            {
                await Task.Delay(DelaySeconds * 1000);
            }
            
            var captureRequest = new CaptureRequestDto
            {
                Mode = GetCaptureMode(),
                DisplayIndex = GetDisplayIndex(),
                DelaySeconds = DelaySeconds
            };
            
            var result = await _automationService.CaptureScreenAsync(captureRequest);
            
            if (result.IsSuccess)
            {
                PreviewImage = ConvertToImageSource(result.Data);
                OnPropertyChanged(nameof(HasPreviewImage));
            }
            else
            {
                await _dialogService.ShowErrorAsync("截图失败", result.ErrorMessage);
            }
        }
        catch (Exception ex)
        {
            await _dialogService.ShowErrorAsync("截图异常", ex.Message);
        }
        finally
        {
            IsCapturing = false;
        }
    }
    
    private CaptureMode GetCaptureMode()
    {
        if (IsFullScreenMode) return CaptureMode.FullScreen;
        if (IsRegionMode) return CaptureMode.Region;
        if (IsWindowMode) return CaptureMode.Window;
        return CaptureMode.FullScreen;
    }
    
    // 其他方法的基础实现...
    private void InitializeDisplays() { /* 实现显示器列表初始化 */ }
    private int GetDisplayIndex() => 0; // 基础实现
    private BitmapSource ConvertToImageSource(byte[] data) => null; // 基础实现
    private async Task SaveImageAsync() { /* 基础实现 */ }
    private void CopyToClipboard() { /* 基础实现 */ }
    private void ClearPreview() => PreviewImage = null;
    private void RefreshDisplays() { /* 基础实现 */ }
    private void BrowsePath() { /* 基础实现 */ }
}
```

### 任务5：创建字库构建控件

#### 5.1 测试先行（Red阶段）

```csharp
// tests/Zsr.Tuse.UI.Tests/Controls/FontBuilderControlTests.cs
[Test]
public void FontBuilderControl_Should_InitializeWithDefaultSettings()
{
    // Arrange & Act
    var control = new FontBuilderControl();
    
    // Assert
    control.Should().NotBeNull();
    var viewModel = control.DataContext as FontBuilderViewModel;
    viewModel.Should().NotBeNull();
    viewModel.EnableBinarization.Should().BeTrue();
    viewModel.BinarizationThreshold.Should().Be(128);
    viewModel.CharacterSet.Should().NotBeNullOrEmpty();
}

[Test]
public void FontBuilderViewModel_Should_ValidateSourceImage()
{
    // Arrange
    var viewModel = CreateFontBuilderViewModel();
    
    // Act & Assert
    viewModel.StartBuildCommand.CanExecute(null).Should().BeFalse("Should require source image");
    
    viewModel.SourceImagePath = "test.png";
    viewModel.CharacterSet = "ABC";
    viewModel.StartBuildCommand.CanExecute(null).Should().BeTrue("Should be enabled with valid input");
}

[Test]
public async Task FontBuilderViewModel_Should_BuildFontSuccessfully()
{
    // Arrange
    var mockAutomationService = new Mock<IAutomationApplicationService>();
    var buildResult = new FontBuildResultDto
    {
        IsSuccess = true,
        CharacterCount = 26,
        OutputPath = "test_font.json"
    };
    
    mockAutomationService
        .Setup(x => x.BuildFontLibraryAsync(It.IsAny<FontBuildRequestDto>(), It.IsAny<IProgress<FontBuildProgressDto>>()))
        .ReturnsAsync(buildResult);
    
    var viewModel = new FontBuilderViewModel(
        mockAutomationService.Object,
        Mock.Of<IDialogService>(),
        Mock.Of<IFileService>());
    
    viewModel.SourceImagePath = "test.png";
    viewModel.CharacterSet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    
    // Act
    await viewModel.StartBuildAsync();
    
    // Assert
    viewModel.BuildProgress.Should().Be(100);
    viewModel.BuildStatus.Should().Be("字库构建完成");
    mockAutomationService.Verify(x => x.BuildFontLibraryAsync(It.IsAny<FontBuildRequestDto>(), It.IsAny<IProgress<FontBuildProgressDto>>()), Times.Once);
}

[Test]
public void FontBuilderControl_Should_SupportDragDrop()
{
    // Arrange
    var control = new FontBuilderControl();
    control.InitializeComponent();
    
    // Assert
    control.AllowDrop.Should().BeTrue("Should support drag and drop for images");
    
    var imageDropArea = control.FindName("ImageDropArea") as Border;
    imageDropArea.Should().NotBeNull("Should have image drop area");
}
```

#### 5.2 最小实现（Green阶段）

```xml
<!-- src/Zsr.Tuse.UI/Controls/FontBuilderControl.xaml -->
<UserControl x:Class="Zsr.Tuse.UI.Controls.FontBuilderControl"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:materialDesign="http://materialdesigninxaml.net/winfx/xaml/themes"
             AllowDrop="True">
    
    <ScrollViewer>
        <StackPanel Margin="20">
            <!-- 源图像选择 -->
            <GroupBox Header="源图像" Margin="0,0,0,20">
                <StackPanel>
                    <StackPanel Orientation="Horizontal" Margin="0,0,0,10">
                        <Button Content="选择图像文件..." 
                                Command="{Binding SelectImageCommand}"
                                Margin="0,0,10,0"/>
                        <TextBlock Text="或拖拽图像到下方区域" VerticalAlignment="Center"/>
                    </StackPanel>
                    
                    <Border x:Name="ImageDropArea" 
                            Height="150" 
                            Background="LightBlue" 
                            BorderBrush="DarkBlue" 
                            BorderThickness="2" 
                            BorderStyle="Dashed"
                            AllowDrop="True"
                            Drop="OnImageDrop"
                            DragOver="OnImageDragOver">
                        <StackPanel HorizontalAlignment="Center" VerticalAlignment="Center">
                            <Image Source="{Binding SourceImage}" 
                                   MaxHeight="130" 
                                   Stretch="Uniform"
                                   Visibility="{Binding SourceImage, Converter={StaticResource NullToVisibilityConverter}}"/>
                            <TextBlock Text="拖拽图像文件到此处" 
                                       HorizontalAlignment="Center"
                                       Visibility="{Binding SourceImage, Converter={StaticResource NullToVisibilityConverter}, ConverterParameter=Inverted}"/>
                        </StackPanel>
                    </Border>
                </StackPanel>
            </GroupBox>
            
            <!-- 字符集设置 -->
            <GroupBox Header="字符集设置" Margin="0,0,0,20">
                <TextBox Text="{Binding CharacterSet}" 
                         AcceptsReturn="True" 
                         TextWrapping="Wrap" 
                         Height="60"
                         ToolTip="输入要构建的字符，如：0123456789ABCD..."/>
            </GroupBox>
            
            <!-- 处理选项 -->
            <GroupBox Header="处理选项" Margin="0,0,0,20">
                <StackPanel>
                    <StackPanel Orientation="Horizontal" Margin="0,0,0,10">
                        <CheckBox Content="启用二值化" 
                                  IsChecked="{Binding EnableBinarization}"
                                  Margin="0,0,20,0"/>
                        <TextBlock Text="阈值：" VerticalAlignment="Center"/>
                        <TextBox Text="{Binding BinarizationThreshold}" 
                                 Width="50" 
                                 IsEnabled="{Binding EnableBinarization}"/>
                    </StackPanel>
                    
                    <StackPanel Orientation="Horizontal" Margin="0,0,0,10">
                        <CheckBox Content="自动降噪" 
                                  IsChecked="{Binding EnableNoiseReduction}"
                                  Margin="0,0,20,0"/>
                        <TextBlock Text="强度：" VerticalAlignment="Center"/>
                        <ComboBox SelectedItem="{Binding NoiseReductionLevel}" 
                                  Width="80"
                                  IsEnabled="{Binding EnableNoiseReduction}">
                            <ComboBoxItem Content="低"/>
                            <ComboBoxItem Content="中等"/>
                            <ComboBoxItem Content="高"/>
                        </ComboBox>
                    </StackPanel>
                    
                    <StackPanel Orientation="Horizontal">
                        <CheckBox Content="尺寸标准化" 
                                  IsChecked="{Binding EnableSizeNormalization}"
                                  Margin="0,0,20,0"/>
                        <TextBlock Text="目标尺寸：" VerticalAlignment="Center"/>
                        <ComboBox SelectedItem="{Binding TargetSizeText}" 
                                  Width="80"
                                  IsEnabled="{Binding EnableSizeNormalization}">
                            <ComboBoxItem Content="16×16"/>
                            <ComboBoxItem Content="24×24"/>
                            <ComboBoxItem Content="32×32"/>
                        </ComboBox>
                    </StackPanel>
                </StackPanel>
            </GroupBox>
            
            <!-- 切分设置 -->
            <GroupBox Header="切分设置" Margin="0,0,0,20">
                <StackPanel>
                    <StackPanel Orientation="Horizontal" Margin="0,0,0,10">
                        <RadioButton Content="自动切分" 
                                     IsChecked="{Binding IsAutomaticSplit}"
                                     Margin="0,0,20,0"/>
                        <RadioButton Content="手动切分" 
                                     IsChecked="{Binding IsManualSplit}"
                                     Margin="0,0,20,0"/>
                        <RadioButton Content="固定网格切分" 
                                     IsChecked="{Binding IsGridSplit}"/>
                    </StackPanel>
                    
                    <StackPanel Orientation="Horizontal">
                        <TextBlock Text="最小字符间距：" VerticalAlignment="Center"/>
                        <TextBox Text="{Binding MinCharacterSpacing}" Width="50"/>
                        <TextBlock Text="像素" VerticalAlignment="Center" Margin="5,0,0,0"/>
                    </StackPanel>
                </StackPanel>
            </GroupBox>
            
            <!-- 字符切分预览区域 -->
            <GroupBox Header="字符切分预览" Margin="0,0,0,20">
                <Border Height="100" Background="White" BorderBrush="Gray" BorderThickness="1">
                    <ScrollViewer HorizontalScrollBarVisibility="Auto" VerticalScrollBarVisibility="Disabled">
                        <ItemsControl ItemsSource="{Binding CharacterPreviews}">
                            <ItemsControl.ItemsPanel>
                                <ItemsPanelTemplate>
                                    <StackPanel Orientation="Horizontal"/>
                                </ItemsPanelTemplate>
                            </ItemsControl.ItemsPanel>
                            <ItemsControl.ItemTemplate>
                                <DataTemplate>
                                    <Border Background="LightGray" Margin="2" Padding="5">
                                        <StackPanel HorizontalAlignment="Center">
                                            <Image Source="{Binding Image}" Width="24" Height="24"/>
                                            <TextBlock Text="{Binding Character}" HorizontalAlignment="Center" FontSize="10"/>
                                        </StackPanel>
                                    </Border>
                                </DataTemplate>
                            </ItemsControl.ItemTemplate>
                        </ItemsControl>
                    </ScrollViewer>
                </Border>
            </GroupBox>
            
            <!-- 输出设置 -->
            <GroupBox Header="输出设置" Margin="0,0,0,20">
                <StackPanel>
                    <StackPanel Orientation="Horizontal" Margin="0,0,0,10">
                        <TextBlock Text="字库名称：" VerticalAlignment="Center"/>
                        <TextBox Text="{Binding FontName}" Width="200" Margin="10,0,0,0"/>
                    </StackPanel>
                    <StackPanel Orientation="Horizontal">
                        <TextBlock Text="保存路径：" VerticalAlignment="Center"/>
                        <TextBox Text="{Binding OutputPath}" Width="300" Margin="10,0,10,0"/>
                        <Button Content="浏览..." Command="{Binding BrowseOutputPathCommand}"/>
                    </StackPanel>
                </StackPanel>
            </GroupBox>
            
            <!-- 操作按钮 -->
            <StackPanel Orientation="Horizontal" HorizontalAlignment="Center" Margin="0,0,0,20">
                <Button Content="开始构建" 
                        Command="{Binding StartBuildCommand}"
                        Style="{StaticResource MaterialDesignRaisedButton}"
                        Margin="0,0,10,0"/>
                <Button Content="预览效果" 
                        Command="{Binding PreviewEffectCommand}"
                        Margin="0,0,10,0"/>
                <Button Content="保存字库" 
                        Command="{Binding SaveFontCommand}"
                        IsEnabled="{Binding HasBuiltFont}"
                        Margin="0,0,10,0"/>
                <Button Content="导入字库" 
                        Command="{Binding ImportFontCommand}"/>
            </StackPanel>
            
            <!-- 进度显示 -->
            <StackPanel Visibility="{Binding IsBuildingInProgress, Converter={StaticResource BoolToVisibilityConverter}}">
                <ProgressBar Value="{Binding BuildProgress}" 
                             Height="20"
                             Margin="0,0,0,10"/>
                <TextBlock Text="{Binding BuildStatus}" 
                           HorizontalAlignment="Center"/>
            </StackPanel>
        </StackPanel>
    </ScrollViewer>
</UserControl>
```

### 任务6和7：文字搜索控件和取色器控件

基于同样的TDD模式，先写测试，再实现基础功能，然后重构优化。

---

## 阶段三：对话框和工具窗口（TDD实施）

### 任务8：实现区域选择对话框

#### 8.1 测试先行（Red阶段）

```csharp
// tests/Zsr.Tuse.UI.Tests/Dialogs/RegionSelectorDialogTests.cs
[Test]
public void RegionSelectorDialog_Should_InitializeFullScreenOverlay()
{
    // Arrange & Act
    var dialog = new RegionSelectorDialog();
    
    // Assert
    dialog.Should().NotBeNull();
    dialog.WindowStyle.Should().Be(WindowStyle.None);
    dialog.AllowsTransparency.Should().BeTrue();
    dialog.WindowState.Should().Be(WindowState.Maximized);
    dialog.Topmost.Should().BeTrue();
}

[Test]
public void RegionSelectorDialog_Should_CaptureMouseEvents()
{
    // Arrange
    var dialog = new RegionSelectorDialog();
    var isSelecting = false;
    
    // Act - 模拟鼠标按下事件
    var mouseDownArgs = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
    {
        RoutedEvent = UIElement.MouseDownEvent
    };
    dialog.RaiseEvent(mouseDownArgs);
    
    // 这里需要通过反射或公开属性检查内部状态
    // 实际实现中应该有更好的方式来测试
    
    // Assert
    dialog.IsMouseCaptured.Should().BeTrue("Should capture mouse when starting selection");
}

[Test]
public void RegionSelectorDialog_Should_UpdateSelectionOnMouseMove()
{
    // Arrange
    var dialog = new RegionSelectorDialog();
    var startPoint = new Point(100, 100);
    var currentPoint = new Point(200, 200);
    
    // Act - 模拟拖拽操作
    SimulateMouseDrag(dialog, startPoint, currentPoint);
    
    // Assert
    var selectedRegion = dialog.SelectedRegion;
    selectedRegion.X.Should().Be(100);
    selectedRegion.Y.Should().Be(100);
    selectedRegion.Width.Should().Be(100);
    selectedRegion.Height.Should().Be(100);
}

private void SimulateMouseDrag(RegionSelectorDialog dialog, Point start, Point end)
{
    // 模拟鼠标按下
    var mouseDownArgs = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
    {
        RoutedEvent = UIElement.MouseDownEvent
    };
    // 设置鼠标位置...
    dialog.RaiseEvent(mouseDownArgs);
    
    // 模拟鼠标移动
    var mouseMoveArgs = new MouseEventArgs(Mouse.PrimaryDevice, 0)
    {
        RoutedEvent = UIElement.MouseMoveEvent
    };
    dialog.RaiseEvent(mouseMoveArgs);
    
    // 模拟鼠标释放
    var mouseUpArgs = new MouseButtonEventArgs(Mouse.PrimaryDevice, 0, MouseButton.Left)
    {
        RoutedEvent = UIElement.MouseUpEvent
    };
    dialog.RaiseEvent(mouseUpArgs);
}
```

---

## 阶段四和五：高级控件、集成和优化（TDD实施）

### 性能测试示例

```csharp
// tests/Zsr.Tuse.UI.Tests/Performance/UIPerformanceTests.cs
[Test]
public void VirtualizedImageList_Should_HandleLargeItemCount()
{
    // Arrange
    var itemCount = 10000;
    var items = Enumerable.Range(0, itemCount)
        .Select(i => new ImageItem { Name = $"Item {i}", ImagePath = $"image{i}.png" })
        .ToList();
    
    var listControl = new VirtualizedImageList { ItemsSource = new ObservableCollection<ImageItem>(items) };
    
    // Act - 测量渲染时间
    var stopwatch = Stopwatch.StartNew();
    listControl.Measure(new Size(800, 600));
    listControl.Arrange(new Rect(0, 0, 800, 600));
    stopwatch.Stop();
    
    // Assert
    stopwatch.ElapsedMilliseconds.Should().BeLessThan(100, "Large lists should render quickly");
    
    // 验证只渲染可见项
    var realizedItemsCount = listControl.GetRealizedItemsCount(); // 需要实现这个方法
    realizedItemsCount.Should().BeLessThan(50, "Should only realize visible items");
}

[Test]
public async Task ImageCacheManager_Should_ManageMemoryEfficiently()
{
    // Arrange
    var cacheManager = new ImageCacheManager();
    cacheManager.SetCacheSize(10 * 1024 * 1024); // 10MB
    
    var initialMemory = GC.GetTotalMemory(false);
    
    // Act - 加载多个图像
    for (int i = 0; i < 100; i++)
    {
        await cacheManager.GetImageAsync($"test_image_{i}.png");
    }
    
    // 强制垃圾回收
    GC.Collect();
    GC.WaitForPendingFinalizers();
    GC.Collect();
    
    var finalMemory = GC.GetTotalMemory(false);
    
    // Assert
    var memoryIncrease = finalMemory - initialMemory;
    memoryIncrease.Should().BeLessThan(15 * 1024 * 1024, "Memory usage should be controlled");
}
```

---

## TDD 最佳实践总结

### 1. 测试策略

#### 单元测试
- **ViewModel测试**：验证属性绑定、命令执行、业务逻辑
- **转换器测试**：验证值转换的正确性
- **自定义控件测试**：验证控件行为和属性

#### 集成测试
- **控件集成**：验证控件与ViewModel的协作
- **服务集成**：验证UI服务与后端服务的协作
- **主题集成**：验证主题切换的完整流程

#### UI自动化测试
- **用户场景测试**：模拟完整的用户操作流程
- **可访问性测试**：验证键盘导航和屏幕阅读器支持
- **响应式测试**：验证不同窗口大小下的布局

### 2. Mock策略

#### 外部依赖Mock
```csharp
// 标准化的Mock创建
public static class MockFactory
{
    public static Mock<IDialogService> CreateDialogServiceMock()
    {
        var mock = new Mock<IDialogService>();
        mock.Setup(x => x.ShowMessageAsync(It.IsAny<string>(), It.IsAny<string>()))
            .Returns(Task.CompletedTask);
        return mock;
    }
    
    public static Mock<IAutomationApplicationService> CreateAutomationServiceMock()
    {
        var mock = new Mock<IAutomationApplicationService>();
        // 设置默认返回值...
        return mock;
    }
}
```

#### ViewModel依赖注入测试
```csharp
[Test]
public void ViewModel_Should_ResolveAllDependencies()
{
    // Arrange
    var services = new ServiceCollection();
    services.AddUIServices();
    var provider = services.BuildServiceProvider();
    
    // Act & Assert - 验证所有ViewModel都能正确创建
    var viewModelTypes = Assembly.GetAssembly(typeof(MainWindowViewModel))
        .GetTypes()
        .Where(t => t.Name.EndsWith("ViewModel") && !t.IsAbstract);
    
    foreach (var type in viewModelTypes)
    {
        var instance = provider.GetService(type);
        instance.Should().NotBeNull($"{type.Name} should be resolvable");
    }
}
```

### 3. 异步测试模式

```csharp
[Test]
public async Task AsyncOperation_Should_UpdateProgressCorrectly()
{
    // Arrange
    var viewModel = CreateViewModelWithMocks();
    var progressValues = new List<double>();
    
    viewModel.PropertyChanged += (s, e) =>
    {
        if (e.PropertyName == nameof(viewModel.Progress))
            progressValues.Add(viewModel.Progress);
    };
    
    // Act
    await viewModel.StartOperationAsync();
    
    // Assert
    progressValues.Should().NotBeEmpty("Progress should be updated during operation");
    progressValues.Last().Should().Be(100, "Final progress should be 100%");
    progressValues.Should().BeInAscendingOrder("Progress should increase monotonically");
}
```

### 4. 测试数据管理

```csharp
// 测试基类，提供通用的测试设施
public abstract class UITestBase
{
    protected ServiceProvider ServiceProvider;
    protected TestDataManager TestDataManager;
    
    [SetUp]
    public virtual void SetUp()
    {
        var services = new ServiceCollection();
        ConfigureTestServices(services);
        ServiceProvider = services.BuildServiceProvider();
        
        TestDataManager = new TestDataManager();
        TestDataManager.SetupTestData();
    }
    
    [TearDown]
    public virtual void TearDown()
    {
        TestDataManager?.CleanupTestData();
        ServiceProvider?.Dispose();
    }
    
    protected virtual void ConfigureTestServices(ServiceCollection services)
    {
        services.AddUIServices();
        // 添加测试专用的Mock服务...
    }
    
    protected T GetService<T>() => ServiceProvider.GetRequiredService<T>();
    protected Mock<T> GetMock<T>() where T : class => Mock.Get(GetService<T>());
}
```

### 5. 持续集成中的UI测试

```csharp
// 标记需要UI线程的测试
[Test, Apartment(ApartmentState.STA)]
public void UITest_RequiresSTAThread()
{
    // WPF相关测试必须在STA线程上运行
}

// 性能基准测试
[Test]
[Category("Performance")]
public void PerformanceTest_ShouldMeetBenchmark()
{
    // 性能测试逻辑
}

// 仅在本地运行的测试（CI中跳过）
[Test]
[Category("LocalOnly")]
public void LocalOnlyTest_VisualVerification()
{
    // 需要人工验证的视觉测试
}
```

---

## 开发检查清单

### 每个任务完成后的检查项

#### 功能检查
- [ ] 所有测试通过（红-绿-重构完成）
- [ ] UI控件按设计规格渲染
- [ ] 数据绑定正确工作
- [ ] 命令能够正确执行
- [ ] 异常情况得到适当处理

#### 质量检查
- [ ] 代码覆盖率达到85%以上
- [ ] 无编译警告
- [ ] 遵循MVVM模式
- [ ] 依赖注入配置正确
- [ ] 内存泄漏检查通过

#### 用户体验检查
- [ ] 界面响应流畅（操作响应时间<200ms）
- [ ] 长时间操作有进度指示
- [ ] 错误消息用户友好
- [ ] 键盘导航支持
- [ ] 主题切换正常工作

#### 集成检查
- [ ] 与现有ViewModel正确集成
- [ ] 与后端服务通信正常
- [ ] 配置持久化正确工作
- [ ] 多显示器支持测试通过

---

## 总结

这个TDD驱动的WPF UI开发指导文档提供了：

1. **完整的TDD流程**：每个开发任务都遵循红-绿-重构循环
2. **具体的测试示例**：涵盖单元测试、集成测试、性能测试
3. **Mock策略**：标准化的依赖Mock方法
4. **质量保证**：多层次的检查清单确保代码质量
5. **最佳实践**：UI测试的特殊考虑和通用模式

通过遵循这个指导文档，开发团队可以：
- 确保UI质量和稳定性
- 提高代码可维护性
- 减少UI相关的bug
- 建立可持续的开发流程

每个阶段的完成都有明确的验收标准，确保项目按计划高质量交付。