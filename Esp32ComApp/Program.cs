using Esp32ComApp.UI;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Log = Serilog.Log;

namespace Esp32ComApp;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        try
        {
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Debug()
                .CreateLogger();
            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using var services = new ServiceCollection()
                .AddSingleton<SerialPortManager>()
                .AddSingleton<MainWindow>()
                .BuildServiceProvider();
            Application.Run(services.GetRequiredService<MainWindow>());
        }
        catch (Exception exception)
        {
            Log.Fatal(exception, "Terminated unexpectedly");
        }
        finally
        {
            Log.CloseAndFlush();
        }
        Thread.Sleep(500);
        Environment.Exit(0);
    }
}