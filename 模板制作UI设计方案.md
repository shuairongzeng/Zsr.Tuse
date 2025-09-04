# Zsr.Tuse 模板制作UI设计方案

## 📋 项目概述

### 背景
基于用户反馈，现有的字库制作流程（CLI的build-font命令）存在以下问题：
- 需要先截图保存文件，再加载图片的繁琐流程
- 缺乏图形化界面，用户体验不够友好
- 无法直观预览字符分割效果
- 手动输入字符顺序容易出错

### 设计目标
- 集成屏幕截图功能，实现一体化操作流程
- 提供多种图片获取方式（截图、文件、剪贴板、拖拽）
- 可视化字符检测和标注过程
- 智能化辅助功能，降低使用门槛
- 与现有架构无缝集成

### 设计原则
- 遵循KISS原则，保持简单可维护
- 渐进式开发，分阶段实施功能
- 用户体验优先，操作流程一气呵成
- 针对实际场景优化（特别是游戏自动化）

## 🎨 界面设计

### 整体布局

```
┌─────────────────────────────────────────────────────────────┐
│                    字库制作工具 v2.0                          │
├─────────────────┬───────────────────────────────────────────┤
│                 │                                         │
│   图片获取区      │           实时预览和操作区                  │
│                 │                                         │
│ ┌─────────────┐ │  ┌─────────────────────────────────────┐ │
│ │ 📸 截图模式   │ │  │                                     │ │
│ │ [区域截图]  │ │  │        图片显示区域                    │ │
│ │ [全屏截图]  │ │  │     (可缩放、平移、标注)               │ │
│ │ [延时3秒]   │ │  │                                     │ │
│ │ [快捷键F9] │ │  └─────────────────────────────────────┘ │
│ └─────────────┘ │                                         │
│ ┌─────────────┐ │  ┌─────────────────────────────────────┐ │
│ │ 📁 其他方式   │ │  │          字符检测与标注               │ │
│ │ [浏览文件]  │ │  │ ┌─────┬─────┬─────┬─────┬─────┐     │ │
│ │ [剪贴板]    │ │  │ │ 登  │ 录  │ 按  │ 钮  │ 确  │     │ │
│ │ [拖拽到此]  │ │  │ │[登] │[录] │[按] │[钮] │[确] │     │ │
│ └─────────────┘ │  │ └─────┴─────┴─────┴─────┴─────┘     │ │
│                 │  └─────────────────────────────────────┘ │
│ ┌─────────────┐ │                                         │
│ │ ⚙️ 检测参数   │ │  ┌─────────────────────────────────────┐ │
│ │ 阈值:[128]  │ │  │           操作控制                    │ │
│ │ 最小宽:[3]  │ │  │ [自动检测] [智能识别] [预览结果]      │ │
│ │ 最小高:[5]  │ │  │ [生成字库] [保存配置] [重置]          │ │
│ └─────────────┘ │  └─────────────────────────────────────┘ │
└─────────────────┴───────────────────────────────────────────┘
```

### 功能分区

#### 1. 图片获取区（左上）
**截图模式**：
- 区域截图：用户拖拽选择屏幕区域
- 全屏截图：直接捕获整个屏幕
- 延时截图：3-10秒延时，给用户准备时间
- 热键截图：全局F9快捷键（可自定义）

**其他方式**：
- 浏览文件：支持PNG/BMP/JPG格式
- 剪贴板：一键粘贴已复制的图片
- 拖拽到此：直接拖拽图片文件到程序

#### 2. 检测参数区（左下）
- 二值化阈值：调整字符分割灵敏度
- 最小宽度/高度：过滤噪点和小字符
- 实时预览参数调整效果

#### 3. 图片预览区（右上）
- 支持缩放、平移操作
- 叠加显示字符边界框
- 实时显示鼠标坐标和像素信息

#### 4. 字符标注区（右中）
- 网格显示检测到的字符区域
- 每个字符下方有输入框供标注
- 支持拖拽调整边界框位置和大小

#### 5. 操作控制区（右下）
- 自动检测：基于参数检测字符边界
- 智能识别：AI辅助字符识别
- 预览结果：显示最终字库效果
- 生成字库：导出JSON格式字库文件

## 🔄 用户操作流程

### 标准流程
```
1. 用户启动字库制作工具
   ↓
2. 选择图片获取方式（推荐：区域截图）
   ↓
3. [区域截图] → 程序最小化 → 用户选择区域 → 确认
   ↓
4. 图片自动加载到预览区，开始字符检测
   ↓
5. 系统显示检测到的字符边界框
   ↓
6. 用户在标注区输入对应字符（支持智能识别辅助）
   ↓
7. 预览最终效果，确认无误
   ↓
8. 生成并保存字库文件
```

### 快速截图流程
```
用户在任意界面按F9 → 程序自动前置 → 选择截图区域 → 直接进入制作流程
```

### 批量处理流程
```
拖拽多个图片文件 → 批量应用相同参数 → 生成多个字库文件
```

## 💻 技术实现方案

### 架构设计

```
UI层 (Windows Forms)
├── AdvancedFontBuilderForm.cs          // 主界面窗体
├── ScreenCaptureForm.cs                // 截图选择窗体
└── CharacterAnnotationControl.cs       // 字符标注控件

Service层扩展
├── IImageAcquisitionService             // 图片获取服务接口
├── ImageAcquisitionService              // 图片获取服务实现
├── IScreenCaptureService                // 截图服务接口
├── ScreenCaptureService                 // 截图服务实现
├── IIntelligentFontService              // 智能字库服务接口
└── IntelligentFontService               // 智能字库服务实现

现有架构集成
├── IFontBuildingService                 // 现有字库构建服务
└── IAutomationApplicationService        // 现有应用服务
```

### 核心接口定义

#### 图片获取服务
```csharp
public interface IImageAcquisitionService
{
    Task<ImageData> CaptureScreenRegionAsync();
    Task<ImageData> CaptureFullScreenAsync();
    Task<ImageData> CaptureWithDelayAsync(int delaySeconds);
    Task<ImageData> LoadFromFileAsync(string filePath);
    Task<ImageData> LoadFromClipboardAsync();
    event EventHandler<ImageCapturedEventArgs> ImageCaptured;
}

public class ImageData
{
    public byte[] Data { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public ImageSourceType Source { get; set; }
    public DateTime CaptureTime { get; set; }
    public string SourcePath { get; set; }
}

public enum ImageSourceType
{
    Screenshot,
    FileLoad,
    Clipboard,
    DragDrop
}
```

#### 截图服务
```csharp
public interface IScreenCaptureService
{
    Task<Rectangle?> ShowRegionSelectorAsync();
    Task<Bitmap> CaptureRegionAsync(Rectangle region);
    Task<Bitmap> CaptureFullScreenAsync();
    void RegisterGlobalHotkey(Keys hotkey, Action callback);
    void UnregisterGlobalHotkey(Keys hotkey);
}
```

#### 智能字库服务
```csharp
public interface IIntelligentFontService : IFontBuildingService
{
    Task<string> SuggestCharacterOrderAsync(List<CharacterBound> bounds, string context = null);
    Task<List<CharacterSuggestion>> RecognizeCharactersAsync(string imagePath, List<CharacterBound> bounds);
    Task<List<SimilarCharacterGroup>> FindSimilarCharactersAsync(List<LabeledCharacterBound> characters);
    Task<ValidationResult> ValidateCharacterLabelsAsync(List<LabeledCharacterBound> labeledBounds);
}

public class CharacterSuggestion
{
    public char SuggestedCharacter { get; set; }
    public double Confidence { get; set; }
    public string Reason { get; set; }
}

public class ValidationResult
{
    public bool IsValid { get; set; }
    public List<ValidationIssue> Issues { get; set; }
}
```

### 截图功能实现

#### 屏幕区域选择
```csharp
public partial class ScreenCaptureForm : Form
{
    private Rectangle _selectionRect;
    private bool _isSelecting;
    private Point _startPoint;

    public ScreenCaptureForm()
    {
        InitializeComponent();
        SetupForm();
    }

    private void SetupForm()
    {
        // 设置全屏透明窗体
        this.FormBorderStyle = FormBorderStyle.None;
        this.WindowState = FormWindowState.Maximized;
        this.BackColor = Color.Black;
        this.Opacity = 0.3;
        this.TopMost = true;
        this.ShowInTaskbar = false;
        this.Cursor = Cursors.Cross;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _isSelecting = true;
            _startPoint = e.Location;
        }
        base.OnMouseDown(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (_isSelecting)
        {
            _selectionRect = new Rectangle(
                Math.Min(_startPoint.X, e.X),
                Math.Min(_startPoint.Y, e.Y),
                Math.Abs(e.X - _startPoint.X),
                Math.Abs(e.Y - _startPoint.Y)
            );
            this.Invalidate();
        }
        base.OnMouseMove(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        
        if (_isSelecting && _selectionRect.Width > 0 && _selectionRect.Height > 0)
        {
            // 绘制选择区域
            using (var pen = new Pen(Color.Red, 2))
            {
                e.Graphics.DrawRectangle(pen, _selectionRect);
            }
            
            // 显示区域信息
            string info = $"{_selectionRect.Width} × {_selectionRect.Height}";
            using (var brush = new SolidBrush(Color.White))
            using (var font = new Font("Arial", 12))
            {
                e.Graphics.DrawString(info, font, brush, 
                    _selectionRect.X, _selectionRect.Y - 25);
            }
        }
    }
}
```

#### 全局热键支持
```csharp
public class GlobalHotkeyManager
{
    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

    [DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    private Dictionary<int, Action> _hotkeyCallbacks = new();
    private IntPtr _windowHandle;

    public void RegisterHotkey(Keys key, Action callback)
    {
        int id = GetHashCode();
        if (RegisterHotKey(_windowHandle, id, 0, (int)key))
        {
            _hotkeyCallbacks[id] = callback;
        }
    }

    protected override void WndProc(ref Message m)
    {
        const int WM_HOTKEY = 0x0312;
        if (m.Msg == WM_HOTKEY)
        {
            int id = m.WParam.ToInt32();
            if (_hotkeyCallbacks.TryGetValue(id, out var callback))
            {
                callback?.Invoke();
            }
        }
        base.WndProc(ref m);
    }
}
```

### 字符标注界面

#### 智能标注控件
```csharp
public partial class CharacterAnnotationControl : UserControl
{
    private List<CharacterBoundWithLabel> _characters;
    private IIntelligentFontService _intelligentService;

    public class CharacterBoundWithLabel
    {
        public CharacterBound Bound { get; set; }
        public string Label { get; set; }
        public bool IsConfirmed { get; set; }
        public double Confidence { get; set; }
        public Bitmap Preview { get; set; }
    }

    private async void AutoRecognize_Click(object sender, EventArgs e)
    {
        var suggestions = await _intelligentService.RecognizeCharactersAsync(
            _imagePath, _characters.Select(c => c.Bound).ToList());

        for (int i = 0; i < suggestions.Count && i < _characters.Count; i++)
        {
            if (suggestions[i].Confidence > 0.7) // 高置信度自动填充
            {
                _characters[i].Label = suggestions[i].SuggestedCharacter.ToString();
                _characters[i].Confidence = suggestions[i].Confidence;
            }
        }

        RefreshDisplay();
    }

    private void RefreshDisplay()
    {
        flowLayoutPanel.Controls.Clear();
        
        foreach (var character in _characters)
        {
            var panel = new Panel { Width = 80, Height = 120 };
            
            // 字符预览图
            var pictureBox = new PictureBox
            {
                Image = character.Preview,
                SizeMode = PictureBoxSizeMode.Zoom,
                Width = 60, Height = 60, Top = 5
            };
            
            // 标注输入框
            var textBox = new TextBox
            {
                Text = character.Label,
                Width = 60, Top = 70,
                BackColor = character.IsConfirmed ? Color.LightGreen : Color.White
            };
            
            // 置信度显示
            var confidenceLabel = new Label
            {
                Text = $"{character.Confidence:P0}",
                Width = 60, Top = 95,
                ForeColor = character.Confidence > 0.8 ? Color.Green : Color.Orange
            };

            panel.Controls.AddRange(new Control[] { pictureBox, textBox, confidenceLabel });
            flowLayoutPanel.Controls.Add(panel);
        }
    }
}
```

## 🎯 智能化功能

### 1. 字符识别辅助

**基于形状的简单识别**：
```csharp
public class SimpleCharacterRecognizer
{
    private readonly Dictionary<string, char[]> _shapePatterns = new()
    {
        ["round"] = new[] { '0', 'O', 'o', '○' },
        ["vertical"] = new[] { '1', 'l', 'I', '|' },
        ["horizontal"] = new[] { '-', '—', '_' }
    };

    public CharacterSuggestion AnalyzeShape(Bitmap characterImage)
    {
        var features = ExtractShapeFeatures(characterImage);
        return SuggestCharacter(features);
    }
}
```

**上下文推断**：
```csharp
public class ContextualRecognizer
{
    public string SuggestSequence(List<CharacterBound> bounds, string context)
    {
        // 基于常见模式推断
        if (context?.Contains("数字") == true)
            return "0123456789";
        if (context?.Contains("英文") == true)
            return "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        if (IsHorizontallyAligned(bounds))
            return SuggestHorizontalSequence(bounds);
        
        return string.Empty;
    }
}
```

### 2. 质量检验

**重复字符检测**：
```csharp
public class QualityValidator
{
    public ValidationResult ValidateLabels(List<LabeledCharacterBound> characters)
    {
        var result = new ValidationResult { IsValid = true, Issues = new List<ValidationIssue>() };

        // 检查重复字符
        var duplicates = characters.GroupBy(c => c.Character)
                                 .Where(g => g.Count() > 1)
                                 .Select(g => g.Key);

        foreach (var duplicate in duplicates)
        {
            result.Issues.Add(new ValidationIssue
            {
                Type = ValidationIssueType.DuplicateCharacter,
                Message = $"字符 '{duplicate}' 重复出现",
                Severity = IssueSeverity.Warning
            });
        }

        // 检查边界框重叠
        for (int i = 0; i < characters.Count; i++)
        {
            for (int j = i + 1; j < characters.Count; j++)
            {
                if (BoundsOverlap(characters[i], characters[j]))
                {
                    result.Issues.Add(new ValidationIssue
                    {
                        Type = ValidationIssueType.OverlappingBounds,
                        Message = $"字符 '{characters[i].Character}' 和 '{characters[j].Character}' 的边界重叠",
                        Severity = IssueSeverity.Error
                    });
                    result.IsValid = false;
                }
            }
        }

        return result;
    }
}
```

## 🔧 与现有架构集成

### 1. 依赖注入配置

```csharp
// 在 ServiceCollectionExtensions.cs 中扩展
public static IServiceCollection AddZsrTuseServices(this IServiceCollection services, 
    Action<ZsrTuseOptions> configureOptions = null)
{
    // 现有服务注册
    services.AddScoped<IFontBuildingService, FontBuildingService>();
    services.AddScoped<IAutomationApplicationService, AutomationApplicationService>();
    
    // 新增UI支持服务
    services.AddScoped<IImageAcquisitionService, ImageAcquisitionService>();
    services.AddScoped<IScreenCaptureService, ScreenCaptureService>();
    services.AddScoped<IIntelligentFontService, IntelligentFontService>();
    services.AddSingleton<GlobalHotkeyManager>();
    
    // 配置选项
    if (configureOptions != null)
    {
        services.Configure(configureOptions);
    }

    return services;
}

public class ZsrTuseOptions
{
    public Keys DefaultHotkey { get; set; } = Keys.F9;
    public int DefaultCaptureDelay { get; set; } = 3;
    public int DefaultThreshold { get; set; } = 128;
    public int DefaultMinWidth { get; set; } = 3;
    public int DefaultMinHeight { get; set; } = 5;
    public double DefaultSimilarity { get; set; } = 0.9;
    public string DefaultSavePath { get; set; } = "fonts";
}
```

### 2. 主程序集成

```csharp
// 在 Program.cs 中
public partial class Program
{
    private static IServiceProvider _serviceProvider;

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        // 配置依赖注入
        var services = new ServiceCollection();
        services.AddZsrTuseServices(options =>
        {
            options.DefaultHotkey = Keys.F9;
            options.DefaultSavePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "fonts");
        });

        _serviceProvider = services.BuildServiceProvider();

        // 启动主窗体
        var mainForm = new Form1(_serviceProvider);
        Application.Run(mainForm);
    }
}
```

### 3. 现有GUI扩展

```csharp
// 在 Form1.cs 中添加新按钮
public partial class Form1 : Form
{
    private readonly IServiceProvider _serviceProvider;

    public Form1(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        _serviceProvider = serviceProvider;
        AddFontBuilderButton();
    }

    private void AddFontBuilderButton()
    {
        var fontBuilderButton = new Button
        {
            Text = "高级字库制作工具",
            Size = new Size(200, 40),
            Location = new Point(20, 200)
        };
        fontBuilderButton.Click += OpenAdvancedFontBuilder;
        this.Controls.Add(fontBuilderButton);
    }

    private void OpenAdvancedFontBuilder(object sender, EventArgs e)
    {
        var imageService = _serviceProvider.GetRequiredService<IImageAcquisitionService>();
        var fontService = _serviceProvider.GetRequiredService<IIntelligentFontService>();
        
        var builderForm = new AdvancedFontBuilderForm(imageService, fontService);
        builderForm.Show();
    }
}
```

## 📈 分阶段实施计划

### 第一阶段：基础功能（2周）
**目标**：实现核心的截图和字符标注功能

**任务清单**：
- ✅ 创建`AdvancedFontBuilderForm`主界面
- ✅ 实现`ScreenCaptureService`基础截图功能
- ✅ 集成现有的`FontBuilder`字符检测逻辑
- ✅ 创建字符标注界面和手动输入功能
- ✅ 实现基本的文件保存功能

**验收标准**：
- 用户可以通过区域截图获取图片
- 系统能够检测并显示字符边界
- 用户可以手动标注字符并生成字库文件

### 第二阶段：交互优化（1周）
**目标**：提升用户体验和操作便利性

**任务清单**：
- ⭐ 添加文件拖拽和剪贴板支持
- ⭐ 实现参数调整和实时预览
- ⭐ 添加延时截图功能
- ⭐ 实现字符边界框的拖拽调整
- ⭐ 添加操作撤销/重做功能

**验收标准**：
- 支持多种图片获取方式
- 用户可以实时调整检测参数
- 提供直观的交互反馈

### 第三阶段：智能化功能（1周）
**目标**：添加AI辅助和自动化功能

**任务清单**：
- 🚀 实现基础的字符形状识别
- 🚀 添加上下文相关的字符序列推断
- 🚀 实现质量检验和错误提示
- 🚀 添加常用字符模板和快速填充
- 🚀 实现配置保存和历史记录

**验收标准**：
- 系统能够自动推断简单字符
- 提供智能的字符序列建议
- 具备完整的错误检查机制

### 第四阶段：高级功能（可选）
**目标**：添加高级功能和性能优化

**任务清单**：
- 🎯 实现全局热键支持
- 🎯 添加批量处理功能
- 🎯 实现字库文件的导入导出
- 🎯 性能优化和内存管理
- 🎯 单元测试和文档完善

## 🔍 测试计划

### 单元测试
```csharp
[TestClass]
public class ScreenCaptureServiceTests
{
    private IScreenCaptureService _captureService;

    [TestInitialize]
    public void Setup()
    {
        _captureService = new ScreenCaptureService();
    }

    [TestMethod]
    public async Task CaptureFullScreen_ShouldReturnValidBitmap()
    {
        // Arrange & Act
        var result = await _captureService.CaptureFullScreenAsync();

        // Assert
        Assert.IsNotNull(result);
        Assert.IsTrue(result.Width > 0);
        Assert.IsTrue(result.Height > 0);
    }

    [TestMethod]
    public async Task CaptureRegion_ShouldReturnCorrectSize()
    {
        // Arrange
        var region = new Rectangle(100, 100, 200, 150);

        // Act
        var result = await _captureService.CaptureRegionAsync(region);

        // Assert
        Assert.AreEqual(200, result.Width);
        Assert.AreEqual(150, result.Height);
    }
}
```

### 集成测试
```csharp
[TestClass]
public class FontBuilderIntegrationTests
{
    private IServiceProvider _serviceProvider;

    [TestInitialize]
    public void Setup()
    {
        var services = new ServiceCollection();
        services.AddZsrTuseServices();
        _serviceProvider = services.BuildServiceProvider();
    }

    [TestMethod]
    public async Task CompleteWorkflow_ShouldGenerateValidFont()
    {
        // Arrange
        var imageService = _serviceProvider.GetRequiredService<IImageAcquisitionService>();
        var fontService = _serviceProvider.GetRequiredService<IIntelligentFontService>();

        // Act: 模拟完整工作流程
        var imageData = await CreateTestImageData();
        var bounds = await fontService.DetectCharacterBoundsAsync(imageData.Data);
        var labeledBounds = CreateTestLabels(bounds);
        var result = await fontService.BuildFontFromBoundsAsync(imageData.Data, labeledBounds, "test_output.json");

        // Assert
        Assert.IsTrue(result);
        Assert.IsTrue(File.Exists("test_output.json"));
    }
}
```

### 用户体验测试
- 截图响应速度测试（目标：<500ms）
- 字符检测准确率测试（目标：>90%）
- 界面操作流畅性测试
- 不同屏幕分辨率兼容性测试

## 📊 性能指标

### 响应时间目标
- 截图操作：< 500ms
- 字符检测：< 2秒（100个字符内）
- 界面响应：< 100ms
- 字库生成：< 3秒

### 内存使用
- 基础内存占用：< 50MB
- 单次截图处理：< 100MB
- 字符缓存：< 200MB

### 兼容性
- Windows 10/11 支持
- .NET 8.0 运行时
- 多显示器环境支持
- 4K高分辨率屏幕支持

## 🔒 安全考虑

### 屏幕截图安全
- 敏感信息提醒：在截图前提醒用户注意屏幕上的敏感信息
- 临时文件管理：及时清理临时截图文件
- 权限控制：最小化系统权限要求

### 数据安全
- 本地处理：所有图片处理均在本地进行
- 无网络传输：不上传任何用户数据到云端
- 文件加密：可选的字库文件加密存储

## 📋 后续优化方向

### 用户体验优化
1. **多语言支持**：界面本地化，支持中英文切换
2. **主题定制**：深色模式，个性化界面主题
3. **快捷键定制**：用户自定义热键和快捷操作
4. **历史记录**：保存最近的操作历史和常用设置

### 技术能力提升
1. **AI识别增强**：集成更先进的OCR技术
2. **批量处理**：支持多文件同时处理
3. **格式扩展**：支持更多字库格式的导入导出
4. **云端同步**：可选的字库文件云端备份

### 生态系统集成
1. **插件系统**：支持第三方插件扩展
2. **API开放**：提供程序化调用接口
3. **模板市场**：内置常用字符模板库
4. **社区分享**：用户可分享字库模板

---

## 📞 文档信息

**文档版本**: v1.0  
**创建日期**: 2024-09-03  
**最后更新**: 2024-09-03  
**文档作者**: Claude Code  
**审核状态**: 待审核  

**相关文档**:
- [用户使用指南.md](./用户使用指南.md)
- [设计方案.md](./设计方案.md)
- [CLAUDE.md](./CLAUDE.md)
- [重构实施文档.md](./重构实施文档.md)