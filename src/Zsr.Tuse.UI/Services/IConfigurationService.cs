namespace Zsr.Tuse.UI.Services;

public interface IConfigurationService
{
    T GetValue<T>(string key, T defaultValue);
    void SetValue<T>(string key, T value);
    bool ContainsKey(string key);
    void Save();
    void Load();
}