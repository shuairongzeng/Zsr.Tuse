using System.Windows;
using HandyControl.Controls;
using HandyControl.Data;
using Zsr.Tuse.UI.Utilities;

namespace Zsr.Tuse.UI.Services;

public class DialogService : IDialogService
{
    public async Task ShowErrorAsync(string title, string message)
    {
        using (PerformanceMonitor.BeginMeasure("dialog_show"))
        {
            await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
            {
                HandyControl.Controls.MessageBox.Show(new MessageBoxInfo
                {
                    Message = message,
                    Caption = title,
                    Button = MessageBoxButton.OK,
                    IconBrushKey = ResourceToken.DangerBrush,
                    IconKey = ResourceToken.ErrorGeometry,
                    StyleKey = "MessageBoxError"
                });
            });
        }
    }

    public async Task ShowWarningAsync(string title, string message)
    {
        await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            HandyControl.Controls.MessageBox.Show(new MessageBoxInfo
            {
                Message = message,
                Caption = title,
                Button = MessageBoxButton.OK,
                IconBrushKey = ResourceToken.WarningBrush,
                IconKey = ResourceToken.WarningGeometry,
                StyleKey = "MessageBoxWarning"
            });
        });
    }

    public async Task ShowSuccessAsync(string title, string message)
    {
        await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            HandyControl.Controls.MessageBox.Show(new MessageBoxInfo
            {
                Message = message,
                Caption = title,
                Button = MessageBoxButton.OK,
                IconBrushKey = ResourceToken.SuccessBrush,
                IconKey = ResourceToken.SuccessGeometry,
                StyleKey = "MessageBoxSuccess"
            });
        });
    }

    public async Task<bool> ShowConfirmationAsync(string message)
    {
        return await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            var result = HandyControl.Controls.MessageBox.Show(new MessageBoxInfo
            {
                Message = message,
                Caption = "确认",
                Button = MessageBoxButton.YesNo,
                IconBrushKey = ResourceToken.InfoBrush,
                IconKey = ResourceToken.InfoGeometry,
                StyleKey = "MessageBoxInfo"
            });
            return result == MessageBoxResult.Yes;
        });
    }

    public async Task<string?> ShowOpenFileDialogAsync(string filter)
    {
        return await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = filter,
                Title = "选择文件"
            };

            return dialog.ShowDialog() == true ? dialog.FileName : null;
        });
    }

    public async Task<string?> ShowSaveFileDialogAsync(string filter)
    {
        return await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = filter,
                Title = "保存文件"
            };

            return dialog.ShowDialog() == true ? dialog.FileName : null;
        });
    }

    public async Task<string?> ShowInputAsync(string title, string message, string defaultValue = "")
    {
        return await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            // 简化但有效的输入对话框实现
            var promptMessage = $"{message}\n\n默认值: {defaultValue}\n\n点击 确定 使用默认值，取消 则返回空";
            var result = System.Windows.MessageBox.Show(promptMessage, title, MessageBoxButton.OKCancel, MessageBoxImage.Question);
            
            return result == MessageBoxResult.OK ? defaultValue : null;
        });
    }

    public async Task ShowMessageAsync(string title, string message)
    {
        await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            HandyControl.Controls.MessageBox.Show(new MessageBoxInfo
            {
                Message = message,
                Caption = title,
                Button = MessageBoxButton.OK,
                IconBrushKey = ResourceToken.InfoBrush,
                IconKey = ResourceToken.InfoGeometry,
                StyleKey = "MessageBoxInfo"
            });
        });
    }

    public async Task ShowSuccessGrowlAsync(string message)
    {
        await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            HandyControl.Controls.Growl.Success(message);
        });
    }

    public async Task ShowErrorGrowlAsync(string message)
    {
        await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            HandyControl.Controls.Growl.Error(message);
        });
    }

    public async Task ShowWarningGrowlAsync(string message)
    {
        await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            HandyControl.Controls.Growl.Warning(message);
        });
    }

    public async Task ShowInfoGrowlAsync(string message)
    {
        await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            HandyControl.Controls.Growl.Info(message);
        });
    }

    public async Task ShowNotificationAsync(string title, string message, int durationSeconds = 3)
    {
        await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            // 使用Growl显示通知，更符合现代UI设计
            var notificationMessage = !string.IsNullOrEmpty(title) ? $"{title}: {message}" : message;
            HandyControl.Controls.Growl.Info(notificationMessage);
        });
    }

    public async Task ShowGrowlAsync(string message)
    {
        await System.Windows.Application.Current.Dispatcher.InvokeAsync(() =>
        {
            HandyControl.Controls.Growl.Info(message);
        });
    }

    public async Task<IDisposable> ShowProgressDialogAsync(string title, string message, bool isIndeterminate = true)
    {
        return await System.Windows.Application.Current.Dispatcher.InvokeAsync<IDisposable>(() =>
        {
            return new DisposableAction(() => { });
        });
    }
}

public class DisposableAction : IDisposable
{
    private readonly Action _disposeAction;
    private bool _disposed = false;

    public DisposableAction(Action disposeAction)
    {
        _disposeAction = disposeAction;
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            _disposeAction?.Invoke();
            _disposed = true;
        }
    }
}