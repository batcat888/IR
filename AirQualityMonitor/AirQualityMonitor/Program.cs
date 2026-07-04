using AirQualityMonitor.Forms;

namespace AirQualityMonitor;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        Services.LogService.Initialize();
        Services.AppConfig.Load();

        Application.Run(new MainForm());
    }
}
