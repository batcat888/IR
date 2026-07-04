using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AirQualityMonitor.Models;

namespace AirQualityMonitor.Services;

public class ApiClient
{
    private readonly HttpClient _httpClient;
    private string _baseUrl = string.Empty;

    public ApiClient()
    {
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };
    }

    public void Configure(string host, int port, string username, string password)
    {
        var scheme = port == 443 ? "https" : "http";
        _baseUrl = $"{scheme}://{host}:{port}";

        var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        _httpClient.DefaultRequestHeaders.Accept.Clear();
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public async Task<List<DeviceDataResponse>> FetchDeviceDataAsync()
    {
        var url = $"{_baseUrl}/api/device-data";
        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<List<DeviceDataResponse>>(json);
        return data ?? new List<DeviceDataResponse>();
    }

    public async Task<UploadResponse> PostDeviceStatusAsync(UploadRequest request)
    {
        var url = $"{_baseUrl}/api/v1/status/data";
        var jsonContent = JsonSerializer.Serialize(request);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(url, content);
        var responseJson = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"HTTP {(int)response.StatusCode}: {responseJson}");
        }

        var result = JsonSerializer.Deserialize<UploadResponse>(responseJson);
        return result ?? new UploadResponse { Success = false, Message = "解析响应失败" };
    }

    public async Task<bool> TestConnectionAsync()
    {
        try
        {
            var request = new UploadRequest
            {
                DeviceName = "test",
                Organization = "test",
                Status = "online",
                StatusJson = new Dictionary<string, object> { ["test"] = 0 }
            };
            await PostDeviceStatusAsync(request);
            return true;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        catch
        {
            return false;
        }
    }
}
