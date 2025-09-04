using System.Globalization;
using System.Text.Json;

namespace Zsr.Tuse.UI.Services;

public class ConfigurationService : IConfigurationService
{
    private readonly Dictionary<string, object> _settings = new();
    private readonly string _configFilePath = System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "Zsr.Tuse",
        "config.json");

    public ConfigurationService()
    {
        Load();
    }

    public T GetValue<T>(string key, T defaultValue)
    {
        if (!_settings.TryGetValue(key, out var value))
            return defaultValue;

        try
        {
            if (value is JsonElement jsonElement)
            {
                return JsonSerializer.Deserialize<T>(jsonElement.GetRawText()) ?? defaultValue;
            }
            
            return (T)Convert.ChangeType(value, typeof(T), CultureInfo.InvariantCulture) ?? defaultValue;
        }
        catch
        {
            return defaultValue;
        }
    }

    public void SetValue<T>(string key, T value)
    {
        _settings[key] = value ?? throw new ArgumentNullException(nameof(value));
        Save();
    }

    public bool ContainsKey(string key)
    {
        return _settings.ContainsKey(key);
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    public void Save()
    {
        try
        {
            var directory = System.IO.Path.GetDirectoryName(_configFilePath);
            if (!string.IsNullOrEmpty(directory) && !System.IO.Directory.Exists(directory))
            {
                System.IO.Directory.CreateDirectory(directory);
            }

            var json = JsonSerializer.Serialize(_settings, JsonOptions);
            
            System.IO.File.WriteAllText(_configFilePath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to save configuration: {ex.Message}");
        }
    }

    public void Load()
    {
        try
        {
            if (!System.IO.File.Exists(_configFilePath))
                return;

            var json = System.IO.File.ReadAllText(_configFilePath);
            var settings = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);
            
            if (settings != null)
            {
                _settings.Clear();
                foreach (var kvp in settings)
                {
                    _settings[kvp.Key] = kvp.Value;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Failed to load configuration: {ex.Message}");
        }
    }
}