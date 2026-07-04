using AirQualityMonitor.Models;

namespace AirQualityMonitor.Services;

public class AlarmService
{
    private readonly Dictionary<string, double> _thresholds = new();
    private bool _enabled = true;
    private readonly HashSet<string> _triggeredAlarms = new();

    public bool SoundEnabled { get; set; }
    public bool Enabled
    {
        get => _enabled;
        set
        {
            _enabled = value;
            if (!value)
                _triggeredAlarms.Clear();
        }
    }

    public event Action<string, double, double>? OnAlarmTriggered;
    public event Action? OnAlarmCleared;

    public void LoadThresholds(Dictionary<string, double> thresholds)
    {
        _thresholds.Clear();
        foreach (var kv in thresholds)
            _thresholds[kv.Key] = kv.Value;
    }

    public void UpdateThreshold(string parameter, double value)
    {
        _thresholds[parameter] = value;
    }

    public Dictionary<string, double> GetThresholds() => new(_thresholds);

    public List<AlarmInfo> CheckAlarms(List<DeviceDataResponse> data)
    {
        if (!_enabled) return new List<AlarmInfo>();

        var alarms = new List<AlarmInfo>();
        var currentTriggers = new HashSet<string>();

        foreach (var station in data)
        {
            foreach (var device in station.Devices)
            {
                foreach (var param in device.Data)
                {
                    if (_thresholds.TryGetValue(param.Parametr, out var threshold) && param.Value > threshold)
                    {
                        var key = $"{station.Name}:{param.Parametr}";
                        currentTriggers.Add(key);

                        alarms.Add(new AlarmInfo
                        {
                            StationName = station.Name,
                            Parameter = param.Parametr,
                            Value = param.Value,
                            Threshold = threshold,
                            Unit = param.Unit,
                            Timestamp = DateTime.Now
                        });

                        if (!_triggeredAlarms.Contains(key))
                        {
                            _triggeredAlarms.Add(key);
                            LogService.Alarm($"报警: {station.Name} - {param.Parametr} = {param.Value} {param.Unit} (阈值: {threshold})");
                            OnAlarmTriggered?.Invoke(param.Parametr, param.Value, threshold);
                        }
                    }
                }
            }
        }

        var cleared = _triggeredAlarms.Except(currentTriggers).ToList();
        foreach (var key in cleared)
            _triggeredAlarms.Remove(key);

        if (cleared.Count > 0 && _triggeredAlarms.Count == 0)
            OnAlarmCleared?.Invoke();

        return alarms;
    }

    public bool HasActiveAlarms() => _triggeredAlarms.Count > 0;
}

public class AlarmInfo
{
    public string StationName { get; set; } = "";
    public string Parameter { get; set; } = "";
    public double Value { get; set; }
    public double Threshold { get; set; }
    public string Unit { get; set; } = "";
    public DateTime Timestamp { get; set; }
}
