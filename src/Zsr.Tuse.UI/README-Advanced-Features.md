# WPF UI 高级功能使用指南

## 概述

本文档介绍了 Zsr.Tuse WPF UI 项目中实现的高级功能，包括 Material Design 升级、UI 动画、性能优化和无障碍功能支持。

## ✨ Material Design 升级

### 已升级的控件

#### 1. FontBuilderControl
- **新特性**：
  - Material Design 卡片布局
  - 带图标的彩色标题栏
  - 优化的输入框和按钮样式
  - 动画进度指示器
  - 响应式设计

#### 2. TextSearchControl
- **新特性**：
  - 智能搜索界面设计
  - 区域选择可视化
  - 滑块和芯片组件
  - 列表视图结果展示
  - 实时进度反馈

#### 3. ColorPickerControl
- **新特性**：
  - 颜色预览卡片
  - 多格式支持界面
  - 颜色分析面板
  - 历史记录列表
  - 交互式取色工具

### 使用方法

```xml
<!-- 在 XAML 中使用升级后的控件 -->
<local:FontBuilderControl />
<local:TextSearchControl />
<local:ColorPickerControl />
```

## 🎬 UI 动画和过渡效果

### 动画资源

项目包含了丰富的动画资源，位于 `Themes/Animations.xaml`：

- **淡入/淡出动画**
- **滑入动画**（从左/右）
- **弹性进入动画**
- **悬浮提升动画**
- **进度脉冲动画**
- **成功通知动画**

### 动画样式

```xml
<!-- 使用动画卡片样式 -->
<materialDesign:Card Style="{StaticResource AnimatedCardStyle}">
    <!-- 内容 -->
</materialDesign:Card>

<!-- 使用动画按钮样式 -->
<Button Style="{StaticResource AnimatedButtonStyle}" 
        Content="点击我" />

<!-- 使用动画文本框样式 -->
<TextBox Style="{StaticResource AnimatedTextBoxStyle}" />
```

### 自定义动画行为

```xml
xmlns:behaviors="http://schemas.microsoft.com/xaml/behaviors"
xmlns:local="clr-namespace:Zsr.Tuse.UI.Controls"

<!-- 页面切换动画 -->
<ContentControl>
    <behaviors:Interaction.Behaviors>
        <local:PageTransitionBehavior TransitionType="SlideLeft" />
    </behaviors:Interaction.Behaviors>
</ContentControl>

<!-- 悬浮动画 -->
<materialDesign:Card>
    <behaviors:Interaction.Behaviors>
        <local:HoverAnimationBehavior HoverElevation="12" />
    </behaviors:Interaction.Behaviors>
</materialDesign:Card>

<!-- 加载动画 -->
<materialDesign:Card>
    <behaviors:Interaction.Behaviors>
        <local:LoadingAnimationBehavior IsLoading="{Binding IsLoading}" />
    </behaviors:Interaction.Behaviors>
</materialDesign:Card>
```

## ⚡ 性能优化

### 服务注册

```csharp
// 在 App.xaml.cs 或启动代码中
services.AddUIServices(); // 基础服务
services.AddExtendedServices(); // 性能和无障碍服务
```

### 性能优化服务

```csharp
// 注入性能优化服务
public MainWindow(IPerformanceOptimizationService performanceService)
{
    InitializeComponent();
    
    // 启用性能优化
    performanceService.EnableVirtualization();
    performanceService.OptimizeRendering();
    performanceService.EnableHardwareAcceleration();
    
    // 监控性能指标
    var metrics = performanceService.GetPerformanceMetrics();
    Console.WriteLine($"内存使用: {metrics.FormattedPrivateMemory}");
    Console.WriteLine($"CPU 使用: {metrics.FormattedCpuUsage}");
}
```

### 图像缓存管理

```csharp
// 注入图像缓存服务
public class MyViewModel
{
    private readonly IImageCacheManager _imageCache;
    
    public MyViewModel(IImageCacheManager imageCache)
    {
        _imageCache = imageCache;
    }
    
    public async Task LoadImageAsync(string imagePath)
    {
        // 自动缓存和优化的图像加载
        var image = await _imageCache.GetImageAsync(imagePath);
        
        // 或者指定最大尺寸以优化内存
        var resizedImage = await _imageCache.GetImageAsync(imagePath, 800, 600);
        
        // 查看缓存统计
        var stats = _imageCache.GetCacheStatistics();
        Console.WriteLine($"缓存命中率: {stats.FormattedHitRatio}");
    }
}
```

### 性能监控

```csharp
// 获取实时性能指标
var metrics = performanceService.GetPerformanceMetrics();

Console.WriteLine($"工作集内存: {metrics.FormattedWorkingSetMemory}");
Console.WriteLine($"私有内存: {metrics.FormattedPrivateMemory}");
Console.WriteLine($"CPU 使用率: {metrics.FormattedCpuUsage}");
Console.WriteLine($"可用内存: {metrics.FormattedAvailableMemory}");
Console.WriteLine($"GC 回收次数: {metrics.GCCollectionCount}");
Console.WriteLine($"渲染层级: {metrics.RenderingTier}");
Console.WriteLine($"硬件加速: {metrics.IsHardwareAccelerated}");
```

## ♿ 无障碍功能支持

### 服务初始化

```csharp
// 在应用启动时初始化无障碍功能
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        
        var serviceProvider = /* 获取服务提供者 */;
        var accessibilityService = serviceProvider.GetRequiredService<IAccessibilityService>();
        
        // 初始化无障碍功能
        accessibilityService.InitializeAccessibility();
    }
}
```

### 设置无障碍属性

```csharp
// 为控件设置无障碍属性
accessibilityService.SetAccessibilityProperties(
    myButton, 
    name: "保存文件按钮", 
    description: "点击此按钮保存当前文档",
    role: AutomationRoles.Button
);

accessibilityService.SetAccessibilityProperties(
    myTextBox,
    name: "文件路径输入框",
    description: "请输入要保存文件的完整路径",
    role: AutomationRoles.TextBox
);
```

### 屏幕阅读器支持

```csharp
// 向屏幕阅读器发送消息
accessibilityService.AnnounceToScreenReader("文件保存成功");
accessibilityService.AnnounceToScreenReader("正在搜索文本，请稍候...", interrupt: true);
```

### 主题和字体缩放

```csharp
// 启用高对比度主题
accessibilityService.SetHighContrastTheme(true);

// 调整字体大小
accessibilityService.SetFontScale(1.2); // 120%
accessibilityService.SetFontScale(1.5); // 150%
```

### 键盘导航

```csharp
// 启用键盘导航
accessibilityService.EnableKeyboardNavigation(myPanel);

// 设置焦点管理
accessibilityService.SetFocusManagement(myControl);
```

### 全局键盘快捷键

应用程序支持以下全局快捷键：

- **Ctrl + F1**: 读取当前焦点元素信息
- **Ctrl + Plus**: 增大字体
- **Ctrl + Minus**: 减小字体
- **Ctrl + 0**: 重置字体大小到默认

### 无障碍设置

```csharp
// 获取当前无障碍设置
var settings = accessibilityService.GetCurrentSettings();

Console.WriteLine($"屏幕阅读器激活: {settings.IsScreenReaderActive}");
Console.WriteLine($"高对比度启用: {settings.IsHighContrastEnabled}");
Console.WriteLine($"字体缩放: {settings.FontScale:P0}");
Console.WriteLine($"动画启用: {settings.IsAnimationEnabled}");
Console.WriteLine($"键盘导航启用: {settings.IsKeyboardNavigationEnabled}");
```

## 🔧 高级进度条控件

### 使用 AnimatedProgressBar

```xml
<local:AnimatedProgressBar 
    Progress="{Binding CurrentProgress}"
    MinProgress="0" 
    MaxProgress="100"
    ProgressStyle="Linear"
    AnimationDuration="0:0:0.5"
    ShowStatusText="True"
    StatusText="{Binding StatusMessage}"
    ProgressBrush="{StaticResource PrimaryBrush}" />
```

```csharp
// 在代码中控制进度条
progressBar.SetProgress(75, animate: true);
progressBar.Complete(animate: true);
progressBar.Reset();

// 监听进度变化事件
progressBar.ProgressChanged += (s, e) => 
{
    Console.WriteLine($"进度从 {e.OldProgress} 变为 {e.NewProgress}");
};
```

## 📚 最佳实践

### 1. 性能优化建议

- **启用虚拟化**：对于大量数据的列表控件
- **使用图像缓存**：避免重复加载图像
- **监控内存使用**：定期检查性能指标
- **启用硬件加速**：提高渲染性能

### 2. 无障碍开发建议

- **设置描述性名称**：为所有交互元素设置有意义的名称
- **提供帮助文本**：解释控件的用途和操作方法
- **支持键盘导航**：确保所有功能都可通过键盘访问
- **测试屏幕阅读器**：验证信息是否正确传达

### 3. 动画使用建议

- **适度使用**：避免过多动画影响用户体验
- **考虑性能**：在低性能设备上可选择禁用动画
- **提供控制**：允许用户启用/禁用动画效果

## 🔍 故障排除

### 常见问题

1. **动画不流畅**
   - 检查硬件加速是否启用
   - 降低动画复杂度
   - 优化渲染性能

2. **内存使用过高**
   - 启用图像缓存
   - 定期清理资源
   - 监控性能指标

3. **无障碍功能不工作**
   - 确认屏幕阅读器软件已安装
   - 检查自动化属性设置
   - 验证焦点管理

4. **服务注入失败**
   - 确认服务已正确注册
   - 检查依赖关系
   - 验证接口实现

## 📞 技术支持

如有问题或需要帮助，请参考：

- 项目文档：`CLAUDE.md`
- 开发指南：`WPF-UI-TDD-Development-Guide.md`
- 测试文档：`tests/` 目录

---

*此文档将随着项目发展持续更新。*