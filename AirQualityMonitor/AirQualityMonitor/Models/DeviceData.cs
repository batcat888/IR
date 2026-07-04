using System.Text.Json.Serialization;

namespace AirQualityMonitor.Models;

public class UploadRequest
{
    [JsonPropertyName("device_name")]
    public string DeviceName { get; set; } = string.Empty;

    [JsonPropertyName("organization")]
    public string Organization { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = "online";

    [JsonPropertyName("status_json")]
    public Dictionary<string, object> StatusJson { get; set; } = new();
}

public class UploadResponse
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("data")]
    public object? Data { get; set; }
}

public class DeviceDataResponse
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("organization_name")]
    public string OrganizationName { get; set; } = string.Empty;

    [JsonPropertyName("address")]
    public string Address { get; set; } = string.Empty;

    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    [JsonPropertyName("timestamp")]
    public string Timestamp { get; set; } = string.Empty;

    [JsonPropertyName("manbaraqami")]
    public int Manbaraqami { get; set; }

    [JsonPropertyName("trubadiametri")]
    public int Trubadiametri { get; set; }

    [JsonPropertyName("stansiya")]
    public string Stansiya { get; set; } = string.Empty;

    [JsonPropertyName("devices")]
    public List<DeviceInfo> Devices { get; set; } = new();
}

public class DeviceInfo
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("data")]
    public List<ParameterData> Data { get; set; } = new();
}

public class ParameterData
{
    [JsonPropertyName("parametr")]
    public string Parametr { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public double Value { get; set; }

    [JsonPropertyName("unit")]
    public string Unit { get; set; } = string.Empty;
}

public class AppSettings
{
    public ServerConfig Server { get; set; } = new();
    public RefreshConfig Refresh { get; set; } = new();
    public AlarmsConfig Alarms { get; set; } = new();
}

public class ServerConfig
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 5656;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RefreshConfig
{
    public int IntervalSeconds { get; set; } = 5;
    public bool AutoStart { get; set; } = true;
}

public class AlarmsConfig
{
    public bool Enabled { get; set; } = true;
    public bool SoundEnabled { get; set; } = false;
    public Dictionary<string, double> Thresholds { get; set; } = new();
}
