using HandyControl.Data;

namespace Zsr.Tuse.UI.Services;

/// <summary>
/// 对话框服务接口 - 升级支持HandyControls功能
/// </summary>
public interface IDialogService
{
    // 基本对话框方法
    Task ShowErrorAsync(string title, string message);
    Task ShowWarningAsync(string title, string message);
    Task ShowSuccessAsync(string title, string message);
    Task<bool> ShowConfirmationAsync(string message);
    Task<string?> ShowOpenFileDialogAsync(string filter);
    Task<string?> ShowSaveFileDialogAsync(string filter);
    Task<string?> ShowInputAsync(string title, string message, string defaultValue = "");
    Task ShowMessageAsync(string title, string message);
    
    // HandyControls Growl通知系统
    Task ShowSuccessGrowlAsync(string message);
    Task ShowErrorGrowlAsync(string message);
    Task ShowWarningGrowlAsync(string message);
    Task ShowInfoGrowlAsync(string message);
    
    // HandyControls 增强功能
    Task ShowNotificationAsync(string title, string message, int durationSeconds = 3);
    Task ShowGrowlAsync(string message);
    Task<IDisposable> ShowProgressDialogAsync(string title, string message, bool isIndeterminate = true);
    
    // 向后兼容方法
    Task ShowErrorAsync(string message) => ShowErrorAsync("错误", message);
    Task ShowWarningAsync(string message) => ShowWarningAsync("警告", message);
    Task ShowSuccessAsync(string message) => ShowSuccessAsync("成功", message);
    Task ShowMessageAsync(string message) => ShowMessageAsync("信息", message);
}