using Avalonia;
using PrimoAutoEletricaAvalonia.Services;
using System;

namespace PrimoAutoEletricaAvalonia;

class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
        var dataService = new LocalDataService();
        var simulationService = new SimulationService(dataService);
        dataService.WriteSetting("Startup", DateTime.UtcNow.ToString("O"));

        if (ShouldRunHeadless(args) || !HasDisplay(args))
        {
            RunHeadlessValidation(args);
            simulationService.Run();
            return;
        }

        try
        {
            Console.WriteLine("[APP] Inicializando interface gráfica...");
            simulationService.Run();
            BuildAvaloniaApp()
                .StartWithClassicDesktopLifetime(args);
        }
        catch (Exception ex) when (ex.Message.Contains("XOpenDisplay", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Display grafico indisponivel. Entrando em modo headless.");
            RunHeadlessValidation(args);
        }
    }

    private static bool ShouldRunHeadless(string[] args) =>
        Array.Exists(args, arg => string.Equals(arg, "--headless", StringComparison.OrdinalIgnoreCase));

    private static bool HasDisplay(string[] args)
    {
        var display = Environment.GetEnvironmentVariable("DISPLAY");
        var wayland = Environment.GetEnvironmentVariable("WAYLAND_DISPLAY");
        return !string.IsNullOrWhiteSpace(display) || !string.IsNullOrWhiteSpace(wayland);
    }

    private static void RunHeadlessValidation(string[] args)
    {
        Console.WriteLine("PrimoAutoEletricaAvalonia inicializacao headless concluida.");
        Console.WriteLine("Modo de validacao: sem display grafico.");
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
