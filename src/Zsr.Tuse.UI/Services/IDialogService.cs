namespace Zsr.Tuse.UI.Services;

public interface IDialogService
{
    Task ShowErrorAsync(string title, string message);
    Task ShowWarningAsync(string title, string message);
    Task ShowSuccessAsync(string title, string message);
    Task<bool> ShowConfirmationAsync(string message);
    Task<string?> ShowOpenFileDialogAsync(string filter);
    Task<string?> ShowSaveFileDialogAsync(string filter);
    Task<string?> ShowInputAsync(string title, string message, string defaultValue = "");
    Task ShowMessageAsync(string title, string message);
    
    // Backward compatibility methods
    Task ShowErrorAsync(string message) => ShowErrorAsync("错误", message);
    Task ShowWarningAsync(string message) => ShowWarningAsync("警告", message);
    Task ShowSuccessAsync(string message) => ShowSuccessAsync("成功", message);
    Task ShowMessageAsync(string message) => ShowMessageAsync("信息", message);
}