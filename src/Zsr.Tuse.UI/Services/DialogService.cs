using System.Windows;

namespace Zsr.Tuse.UI.Services;

public class DialogService : IDialogService
{
    public async Task ShowErrorAsync(string title, string message)
    {
        await Task.Run(() =>
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
            });
        });
    }

    public async Task ShowWarningAsync(string title, string message)
    {
        await Task.Run(() =>
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Warning);
            });
        });
    }

    public async Task ShowSuccessAsync(string title, string message)
    {
        await Task.Run(() =>
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
            });
        });
    }

    public async Task<bool> ShowConfirmationAsync(string message)
    {
        return await Task.Run(() =>
        {
            return System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                var result = MessageBox.Show(message, "确认", MessageBoxButton.YesNo, MessageBoxImage.Question);
                return result == MessageBoxResult.Yes;
            });
        });
    }

    public async Task<string?> ShowOpenFileDialogAsync(string filter)
    {
        return await Task.Run(() =>
        {
            return System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                var dialog = new Microsoft.Win32.OpenFileDialog
                {
                    Filter = filter
                };

                return dialog.ShowDialog() == true ? dialog.FileName : null;
            });
        });
    }

    public async Task<string?> ShowSaveFileDialogAsync(string filter)
    {
        return await Task.Run(() =>
        {
            return System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                var dialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = filter
                };

                return dialog.ShowDialog() == true ? dialog.FileName : null;
            });
        });
    }

    public async Task<string?> ShowInputAsync(string title, string message, string defaultValue = "")
    {
        return await Task.Run(() =>
        {
            return System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                // Simple input dialog using MessageBox for now
                // In a real application, you would create a custom WPF input dialog
                var promptMessage = $"{message}\n\n默认值: {defaultValue}\n\n点击 OK 使用默认值，Cancel 取消";
                var result = MessageBox.Show(promptMessage, title, MessageBoxButton.OKCancel, MessageBoxImage.Question);
                
                return result == MessageBoxResult.OK ? defaultValue : null;
            });
        });
    }

    public async Task ShowMessageAsync(string title, string message)
    {
        await Task.Run(() =>
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);
            });
        });
    }
}