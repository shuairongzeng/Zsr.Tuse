namespace Zsr.Tuse.UI.Services;

public interface IThemeService
{
    void SetTheme(bool isDarkTheme);
    bool IsDarkTheme { get; }
    event EventHandler<bool>? ThemeChanged;
}