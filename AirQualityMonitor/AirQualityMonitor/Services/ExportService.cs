using System.Text;
using System.Text.Json;
using ClosedXML.Excel;
using CsvHelper;
using System.Globalization;
using AirQualityMonitor.Models;

namespace AirQualityMonitor.Services;

public class ExportService
{
    public static void ExportToCsv(List<DeviceDataResponse> data, string filePath)
    {
        var records = FlattenData(data);

        using var writer = new StreamWriter(filePath, false, Encoding.UTF8);
        using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
        csv.WriteRecords(records);
    }

    public static void ExportToExcel(List<DeviceDataResponse> data, string filePath)
    {
        var records = FlattenData(data);

        using var workbook = new XLWorkbook();
        var ws = workbook.Worksheets.Add("数据");

        ws.Cell(1, 1).Value = "站点名称";
        ws.Cell(1, 2).Value = "组织名称";
        ws.Cell(1, 3).Value = "地址";
        ws.Cell(1, 4).Value = "纬度";
        ws.Cell(1, 5).Value = "经度";
        ws.Cell(1, 6).Value = "设备名称";
        ws.Cell(1, 7).Value = "参数";
        ws.Cell(1, 8).Value = "数值";
        ws.Cell(1, 9).Value = "单位";
        ws.Cell(1, 10).Value = "时间";

        for (int i = 0; i < records.Count; i++)
        {
            var r = records[i];
            var row = i + 2;
            ws.Cell(row, 1).Value = r.StationName;
            ws.Cell(row, 2).Value = r.OrganizationName;
            ws.Cell(row, 3).Value = r.Address;
            ws.Cell(row, 4).Value = r.Latitude;
            ws.Cell(row, 5).Value = r.Longitude;
            ws.Cell(row, 6).Value = r.DeviceName;
            ws.Cell(row, 7).Value = r.Parameter;
            ws.Cell(row, 8).Value = r.Value;
            ws.Cell(row, 9).Value = r.Unit;
            ws.Cell(row, 10).Value = r.Timestamp;
        }

        ws.Columns().AdjustToContents();
        workbook.SaveAs(filePath);
    }

    public static void ExportToJson(List<DeviceDataResponse> data, string filePath)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        var json = JsonSerializer.Serialize(data, options);
        File.WriteAllText(filePath, json, Encoding.UTF8);
    }

    private static List<FlatRecord> FlattenData(List<DeviceDataResponse> data)
    {
        var records = new List<FlatRecord>();
        foreach (var station in data)
        {
            foreach (var device in station.Devices)
            {
                foreach (var param in device.Data)
                {
                    records.Add(new FlatRecord
                    {
                        StationName = station.Name,
                        OrganizationName = station.OrganizationName,
                        Address = station.Address,
                        Latitude = station.Latitude,
                        Longitude = station.Longitude,
                        DeviceName = device.Name,
                        Parameter = param.Parametr,
                        Value = param.Value,
                        Unit = param.Unit,
                        Timestamp = station.Timestamp
                    });
                }
            }
        }
        return records;
    }

    private class FlatRecord
    {
        public string StationName { get; set; } = "";
        public string OrganizationName { get; set; } = "";
        public string Address { get; set; } = "";
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string DeviceName { get; set; } = "";
        public string Parameter { get; set; } = "";
        public double Value { get; set; }
        public string Unit { get; set; } = "";
        public string Timestamp { get; set; } = "";
    }
}
