using CommunityToolkit.Mvvm.ComponentModel;

namespace Zsr.Tuse.UI.ViewModels;

public abstract class ViewModelBase : ObservableObject, IDisposable
{
    private string _statusText = "就绪";
    private bool _isBusy = false;

    public string StatusText
    {
        get => _statusText;
        set => SetProperty(ref _statusText, value);
    }

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    protected virtual void Dispose(bool disposing)
    {
        // Override in derived classes if needed
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
}