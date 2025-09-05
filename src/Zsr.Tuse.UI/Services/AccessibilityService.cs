using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Zsr.Tuse.UI.Services;

/// <summary>
/// 无障碍功能服务接口
/// </summary>
public interface IAccessibilityService
{
    void InitializeAccessibility();
    void SetAccessibilityProperties(FrameworkElement element, string name, string description, AutomationRoles role = AutomationRoles.None);
    void AnnounceToScreenReader(string message, bool interrupt = false);
    void SetHighContrastTheme(bool enable);
    void SetFontScale(double scale);
    void EnableKeyboardNavigation(Panel container);
    void SetFocusManagement(FrameworkElement element);
    AccessibilitySettings GetCurrentSettings();
}

/// <summary>
/// 无障碍功能服务实现
/// </summary>
public class AccessibilityService : IAccessibilityService
{
    private readonly DispatcherTimer _announceTimer;
    private readonly Queue<string> _announceQueue;
    private AccessibilitySettings _settings;
    private readonly Dictionary<FrameworkElement, AccessibilityInfo> _elementAccessibilityInfo;

    public AccessibilityService()
    {
        _announceTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _announceTimer.Tick += OnAnnounceTick;
        
        _announceQueue = new Queue<string>();
        _elementAccessibilityInfo = new Dictionary<FrameworkElement, AccessibilityInfo>();
        
        _settings = new AccessibilitySettings();
        LoadAccessibilitySettings();
    }

    public void InitializeAccessibility()
    {
        // 启用自动化模式 - 注释无效的方法调用
        // AutomationElement.RootElement.SetCurrentPropertyValue(
        //     AutomationElement.IsEnabledProperty, true);
        
        // 设置应用程序的可访问性属性
        if (System.Windows.Application.Current.MainWindow != null)
        {
            AutomationProperties.SetName(System.Windows.Application.Current.MainWindow, "Zsr.Tuse 智能屏幕自动化工具");
            AutomationProperties.SetHelpText(System.Windows.Application.Current.MainWindow, 
                "这是一个用于屏幕文本识别和自动化操作的工具应用程序");
            // Note: AccessibilityView 无效，暂时注释
            // AutomationProperties.SetAccessibilityView(System.Windows.Application.Current.MainWindow, AccessibilityView.Content);
        }
        
        // 注册全局键盘快捷键
        RegisterGlobalKeyboardShortcuts();
        
        // 应用当前设置
        ApplyAccessibilitySettings();
    }

    public void SetAccessibilityProperties(FrameworkElement element, string name, string description, AutomationRoles role = AutomationRoles.None)
    {
        if (element == null) return;

        // 设置基本属性
        AutomationProperties.SetName(element, name);
        AutomationProperties.SetHelpText(element, description);
        
        // 设置角色
        if (role != AutomationRoles.None)
        {
            AutomationProperties.SetAutomationId(element, $"{role}_{name}");
        }
        
        // 确保元素在可访问性树中可见
        // Note: AccessibilityView 无效，暂时注释
        // AutomationProperties.SetAccessibilityView(element, AccessibilityView.Content);
        
        // 存储扩展信息
        var accessibilityInfo = new AccessibilityInfo
        {
            Name = name,
            Description = description,
            Role = role,
            Element = element
        };
        
        _elementAccessibilityInfo[element] = accessibilityInfo;
        
        // 为交互元素添加键盘支持
        if (element is Control control)
        {
            EnsureKeyboardAccess(control);
        }
    }

    public void AnnounceToScreenReader(string message, bool interrupt = false)
    {
        if (string.IsNullOrEmpty(message)) return;

        if (interrupt)
        {
            _announceQueue.Clear();
        }
        
        _announceQueue.Enqueue(message);
        
        if (!_announceTimer.IsEnabled)
        {
            _announceTimer.Start();
            ProcessNextAnnouncement();
        }
    }

    public void SetHighContrastTheme(bool enable)
    {
        _settings.IsHighContrastEnabled = enable;
        
        if (System.Windows.Application.Current.Resources != null)
        {
            var themeResourceUri = enable 
                ? "Themes/HighContrastTheme.xaml" 
                : "Themes/DefaultTheme.xaml";
            
            try
            {
                var themeDict = new ResourceDictionary
                {
                    Source = new Uri($"pack://application:,,,/{themeResourceUri}")
                };
                
                System.Windows.Application.Current.Resources.MergedDictionaries.Clear();
                System.Windows.Application.Current.Resources.MergedDictionaries.Add(themeDict);
                
                AnnounceToScreenReader($"主题已切换为{(enable ? "高对比度" : "默认")}模式");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to apply theme: {ex.Message}");
            }
        }
    }

    public void SetFontScale(double scale)
    {
        _settings.FontScale = Math.Max(0.8, Math.Min(3.0, scale)); // 限制在合理范围内
        
        if (System.Windows.Application.Current.MainWindow != null)
        {
            ApplyFontScaleToElement(System.Windows.Application.Current.MainWindow, _settings.FontScale);
        }
        
        AnnounceToScreenReader($"字体大小已调整为 {_settings.FontScale:P0}");
    }

    public void EnableKeyboardNavigation(Panel container)
    {
        if (container == null) return;

        // 确保所有子控件都可以通过键盘访问
        foreach (UIElement child in container.Children)
        {
            if (child is Control control)
            {
                EnsureKeyboardAccess(control);
            }
            else if (child is Panel panel)
            {
                EnableKeyboardNavigation(panel);
            }
        }
        
        // 设置键盘导航行为
        KeyboardNavigation.SetTabNavigation(container, KeyboardNavigationMode.Cycle);
        KeyboardNavigation.SetDirectionalNavigation(container, KeyboardNavigationMode.Cycle);
        KeyboardNavigation.SetControlTabNavigation(container, KeyboardNavigationMode.Cycle);
    }

    public void SetFocusManagement(FrameworkElement element)
    {
        if (element == null) return;

        element.GotFocus += OnElementGotFocus;
        element.LostFocus += OnElementLostFocus;
        
        // 添加焦点视觉反馈
        if (element is Control control)
        {
            control.FocusVisualStyle = CreateAccessibleFocusStyle();
        }
    }

    public AccessibilitySettings GetCurrentSettings()
    {
        return _settings.Clone();
    }

    private void LoadAccessibilitySettings()
    {
        // 检测系统无障碍设置
        _settings.IsScreenReaderActive = SystemParameters.HighContrast;
        _settings.IsHighContrastEnabled = SystemParameters.HighContrast;
        
        // 检测字体缩放
        var dpi = VisualTreeHelper.GetDpi(System.Windows.Application.Current.MainWindow ?? new Window());
        _settings.FontScale = dpi.DpiScaleX;
        
        // 其他系统设置
        _settings.IsAnimationEnabled = SystemParameters.ClientAreaAnimation;
        _settings.KeyboardDelay = SystemParameters.KeyboardDelay;
    }

    private void ApplyAccessibilitySettings()
    {
        if (_settings.IsHighContrastEnabled)
        {
            SetHighContrastTheme(true);
        }
        
        if (Math.Abs(_settings.FontScale - 1.0) > 0.01)
        {
            SetFontScale(_settings.FontScale);
        }
    }

    private void RegisterGlobalKeyboardShortcuts()
    {
        if (System.Windows.Application.Current.MainWindow != null)
        {
            System.Windows.Application.Current.MainWindow.KeyDown += OnGlobalKeyDown;
        }
    }

    private void OnGlobalKeyDown(object sender, KeyEventArgs e)
    {
        // Ctrl + F1: 读取当前焦点元素信息
        if (e.Key == Key.F1 && Keyboard.Modifiers == ModifierKeys.Control)
        {
            AnnounceCurrentFocus();
            e.Handled = true;
        }
        // Ctrl + Plus: 增大字体
        else if (e.Key == Key.OemPlus && Keyboard.Modifiers == ModifierKeys.Control)
        {
            SetFontScale(_settings.FontScale * 1.1);
            e.Handled = true;
        }
        // Ctrl + Minus: 减小字体
        else if (e.Key == Key.OemMinus && Keyboard.Modifiers == ModifierKeys.Control)
        {
            SetFontScale(_settings.FontScale * 0.9);
            e.Handled = true;
        }
        // Ctrl + 0: 重置字体大小
        else if (e.Key == Key.D0 && Keyboard.Modifiers == ModifierKeys.Control)
        {
            SetFontScale(1.0);
            e.Handled = true;
        }
    }

    private void AnnounceCurrentFocus()
    {
        var focusedElement = Keyboard.FocusedElement as FrameworkElement;
        if (focusedElement == null)
        {
            AnnounceToScreenReader("当前没有焦点元素");
            return;
        }

        var name = AutomationProperties.GetName(focusedElement);
        var helpText = AutomationProperties.GetHelpText(focusedElement);
        
        if (_elementAccessibilityInfo.TryGetValue(focusedElement, out var info))
        {
            var message = $"{info.Role}: {name}";
            if (!string.IsNullOrEmpty(helpText))
            {
                message += $", {helpText}";
            }
            AnnounceToScreenReader(message);
        }
        else
        {
            AnnounceToScreenReader($"当前焦点: {name ?? focusedElement.GetType().Name}");
        }
    }

    private void OnElementGotFocus(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && _settings.IsScreenReaderActive)
        {
            var name = AutomationProperties.GetName(element);
            if (!string.IsNullOrEmpty(name))
            {
                AnnounceToScreenReader($"焦点移至: {name}");
            }
        }
    }

    private void OnElementLostFocus(object sender, RoutedEventArgs e)
    {
        // 可以在这里添加失去焦点时的处理逻辑
    }

    private void EnsureKeyboardAccess(Control control)
    {
        if (!control.IsTabStop)
        {
            control.IsTabStop = true;
        }
        
        if (control.TabIndex == 0)
        {
            control.TabIndex = GetNextTabIndex();
        }
        
        SetFocusManagement(control);
    }

    private int GetNextTabIndex()
    {
        // 简单的 TabIndex 分配逻辑
        return _elementAccessibilityInfo.Count + 1;
    }

    private Style CreateAccessibleFocusStyle()
    {
        var style = new Style();
        var template = new ControlTemplate();
        
        var rectangle = new FrameworkElementFactory(typeof(Rectangle));
        rectangle.SetValue(Rectangle.StrokeProperty, Brushes.Black);
        rectangle.SetValue(Rectangle.StrokeThicknessProperty, 2.0);
        rectangle.SetValue(Rectangle.StrokeDashArrayProperty, new DoubleCollection { 1, 2 });
        rectangle.SetValue(Rectangle.SnapsToDevicePixelsProperty, true);
        
        template.VisualTree = rectangle;
        style.Setters.Add(new Setter(Control.TemplateProperty, template));
        
        return style;
    }

    private void ApplyFontScaleToElement(DependencyObject element, double scale)
    {
        if (element is Control control)
        {
            control.FontSize *= scale;
        }
        else if (element is TextBlock textBlock)
        {
            textBlock.FontSize *= scale;
        }
        
        var childrenCount = VisualTreeHelper.GetChildrenCount(element);
        for (int i = 0; i < childrenCount; i++)
        {
            var child = VisualTreeHelper.GetChild(element, i);
            ApplyFontScaleToElement(child, scale);
        }
    }

    private void OnAnnounceTick(object sender, EventArgs e)
    {
        ProcessNextAnnouncement();
    }

    private void ProcessNextAnnouncement()
    {
        if (_announceQueue.Count == 0)
        {
            _announceTimer.Stop();
            return;
        }
        
        var message = _announceQueue.Dequeue();
        
        // 通过自动化系统发送通知
        if (AutomationPeer.ListenerExists(AutomationEvents.LiveRegionChanged))
        {
            var peer = UIElementAutomationPeer.CreatePeerForElement(System.Windows.Application.Current.MainWindow);
            peer?.RaiseNotificationEvent(AutomationNotificationKind.ActionCompleted,
                AutomationNotificationProcessing.ImportantMostRecent, message, Guid.NewGuid().ToString());
        }
    }
}

/// <summary>
/// 无障碍设置类
/// </summary>
public class AccessibilitySettings
{
    public bool IsScreenReaderActive { get; set; }
    public bool IsHighContrastEnabled { get; set; }
    public double FontScale { get; set; } = 1.0;
    public bool IsAnimationEnabled { get; set; } = true;
    public int KeyboardDelay { get; set; }
    public bool IsKeyboardNavigationEnabled { get; set; } = true;
    public bool IsVoiceAnnouncementEnabled { get; set; } = true;
    
    public AccessibilitySettings Clone()
    {
        return new AccessibilitySettings
        {
            IsScreenReaderActive = IsScreenReaderActive,
            IsHighContrastEnabled = IsHighContrastEnabled,
            FontScale = FontScale,
            IsAnimationEnabled = IsAnimationEnabled,
            KeyboardDelay = KeyboardDelay,
            IsKeyboardNavigationEnabled = IsKeyboardNavigationEnabled,
            IsVoiceAnnouncementEnabled = IsVoiceAnnouncementEnabled
        };
    }
}

/// <summary>
/// 元素可访问性信息
/// </summary>
internal class AccessibilityInfo
{
    public string Name { get; set; }
    public string Description { get; set; }
    public AutomationRoles Role { get; set; }
    public FrameworkElement Element { get; set; }
}

/// <summary>
/// 自动化角色枚举
/// </summary>
public enum AutomationRoles
{
    None,
    Button,
    TextBox,
    Label,
    ListBox,
    ComboBox,
    CheckBox,
    RadioButton,
    ProgressBar,
    Slider,
    Menu,
    Dialog,
    Window,
    Panel,
    Image,
    Link,
    Table,
    Tree,
    Tab,
    Group,
    Separator,
    ToolTip,
    StatusBar
}