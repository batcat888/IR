using Microsoft.Extensions.Configuration;
using AirQualityMonitor.Models;

namespace AirQualityMonitor.Services;

public class AppConfig
{
    private static AppSettings? _settings;
    private static readonly string ConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

    public static AppSettings Settings
    {
        get
        {
            if (_settings == null)
                Load();
            return _settings!;
        }
    }

    public static void Load()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false);

        var config = builder.Build();
        _settings = config.Get<AppSettings>() ?? new AppSettings();
    }

    public static void Save()
    {
        var json = System.Text.Json.JsonSerializer.Serialize(_settings, new System.Text.Json.JsonSerializerOptions
        {
            WriteIndented = true
        });
        File.WriteAllText(ConfigPath, json);
    }
}
