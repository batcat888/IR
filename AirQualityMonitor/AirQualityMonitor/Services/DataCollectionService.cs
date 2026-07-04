using System.Diagnostics;
using AirQualityMonitor.Models;

namespace AirQualityMonitor.Services;

public class DataCollectionService
{
    private readonly ApiClient _apiClient;
    private readonly AlarmService _alarmService;
    private System.Windows.Forms.Timer? _timer;
    private bool _isRunning;
    private int _intervalMs = 5000;
    private DateTime _lastUpdateTime;

    public event Action<List<DeviceDataResponse>>? OnDataReceived;
    public event Action<UploadResponse>? OnUploadCompleted;
    public event Action<string>? OnStatusChanged;
    public event Action<TimeSpan, DateTime>? OnRefreshCompleted;
    public event Action<string>? OnError;

    public bool IsRunning => _isRunning;
    public DateTime LastUpdateTime => _lastUpdateTime;
    public List<DeviceDataResponse> LastData { get; private set; } = new();
    public UploadResponse? LastUploadResponse { get; private set; }

    public DataCollectionService(ApiClient apiClient, AlarmService alarmService)
    {
        _apiClient = apiClient;
        _alarmService = alarmService;
    }

    public void SetInterval(int seconds)
    {
        _intervalMs = seconds * 1000;
        if (_timer != null)
            _timer.Interval = _intervalMs;
    }

    public void Start()
    {
        if (_isRunning) return;

        _isRunning = true;
        _timer = new System.Windows.Forms.Timer { Interval = 100 };
        _timer.Tick += async (s, e) =>
        {
            _timer.Stop();
            await FetchDataAsync();
            if (_isRunning && _timer != null)
            {
                _timer.Interval = _intervalMs;
                _timer.Start();
            }
        };
        _timer.Start();

        OnStatusChanged?.Invoke("正在采集");
        LogService.Info("数据采集服务已启动");
    }

    public void Stop()
    {
        _isRunning = false;
        _timer?.Stop();
        _timer?.Dispose();
        _timer = null;

        OnStatusChanged?.Invoke("已停止");
        LogService.Info("数据采集服务已停止");
    }

    public async Task<UploadResponse> UploadDataAsync(UploadRequest request)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var response = await _apiClient.PostDeviceStatusAsync(request);
            sw.Stop();

            LastUploadResponse = response;
            _lastUpdateTime = DateTime.Now;

            OnUploadCompleted?.Invoke(response);
            OnRefreshCompleted?.Invoke(sw.Elapsed, _lastUpdateTime);

            if (response.Success)
                LogService.Info($"上报成功 - {request.DeviceName}, 耗时 {sw.ElapsedMilliseconds}ms");
            else
                LogService.Warn($"上报返回失败: {response.Message}");

            return response;
        }
        catch (HttpRequestException ex)
        {
            sw.Stop();
            var msg = $"HTTP 错误: {ex.Message}";
            LogService.Error(msg, ex);
            OnError?.Invoke(msg);
            OnRefreshCompleted?.Invoke(sw.Elapsed, _lastUpdateTime);
            throw;
        }
        catch (Exception ex)
        {
            sw.Stop();
            var msg = $"上报失败: {ex.Message}";
            LogService.Error(msg, ex);
            OnError?.Invoke(msg);
            OnRefreshCompleted?.Invoke(sw.Elapsed, _lastUpdateTime);
            throw;
        }
    }

    private async Task FetchDataAsync()
    {
        var sw = Stopwatch.StartNew();
        try
        {
            var data = await _apiClient.FetchDeviceDataAsync();
            sw.Stop();

            LastData = data;
            _lastUpdateTime = DateTime.Now;

            OnDataReceived?.Invoke(data);
            OnRefreshCompleted?.Invoke(sw.Elapsed, _lastUpdateTime);

            var alarms = _alarmService.CheckAlarms(data);
            LogService.Info($"读取成功 - {data.Count} 个站点, 耗时 {sw.ElapsedMilliseconds}ms");
        }
        catch (HttpRequestException ex)
        {
            sw.Stop();
            var msg = $"HTTP 错误: {ex.Message}";
            LogService.Error(msg, ex);
            OnError?.Invoke(msg);
            OnRefreshCompleted?.Invoke(sw.Elapsed, _lastUpdateTime);
        }
        catch (System.Text.Json.JsonException ex)
        {
            sw.Stop();
            var msg = $"JSON 解析失败: {ex.Message}";
            LogService.Error(msg, ex);
            OnError?.Invoke(msg);
            OnRefreshCompleted?.Invoke(sw.Elapsed, _lastUpdateTime);
        }
        catch (Exception ex)
        {
            sw.Stop();
            var msg = $"读取失败: {ex.Message}";
            LogService.Error(msg, ex);
            OnError?.Invoke(msg);
            OnRefreshCompleted?.Invoke(sw.Elapsed, _lastUpdateTime);
        }
    }

    public async Task<bool> ConnectAsync()
    {
        var result = await _apiClient.TestConnectionAsync();
        if (result)
        {
            OnStatusChanged?.Invoke("已连接");
            LogService.Info("连接服务器成功");
        }
        else
        {
            OnStatusChanged?.Invoke("连接失败");
            LogService.Error("连接服务器失败");
        }
        return result;
    }

    public async Task FetchOnceAsync()
    {
        await FetchDataAsync();
    }
}
