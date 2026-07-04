using Serilog;
using Serilog.Events;

namespace AirQualityMonitor.Services;

public class LogService
{
    private static ILogger? _logger;
    private static readonly object _lock = new();

    public static event Action<string>? OnLogAdded;

    public static void Initialize()
    {
        var logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
        Directory.CreateDirectory(logDir);

        var logFile = Path.Combine(logDir, $"{DateTime.Now:yyyyMMdd}.log");

        _logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File(logFile,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level}] {Message}{NewLine}{Exception}",
                rollingInterval: RollingInterval.Day)
            .CreateLogger();

        Info("日志系统初始化完成");
    }

    public static void Info(string message)
    {
        lock (_lock)
        {
            _logger?.Information(message);
            OnLogAdded?.Invoke($"[信息] {DateTime.Now:HH:mm:ss} {message}");
        }
    }

    public static void Warn(string message)
    {
        lock (_lock)
        {
            _logger?.Warning(message);
            OnLogAdded?.Invoke($"[警告] {DateTime.Now:HH:mm:ss} {message}");
        }
    }

    public static void Error(string message, Exception? ex = null)
    {
        lock (_lock)
        {
            _logger?.Error(ex, message);
            OnLogAdded?.Invoke($"[错误] {DateTime.Now:HH:mm:ss} {message}");
        }
    }

    public static void Alarm(string message)
    {
        lock (_lock)
        {
            _logger?.Warning("【报警】{Message}", message);
            OnLogAdded?.Invoke($"[报警] {DateTime.Now:HH:mm:ss} {message}");
        }
    }

    public static string GetLogFilePath()
    {
        var logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
        return Path.Combine(logDir, $"{DateTime.Now:yyyyMMdd}.log");
    }
}
