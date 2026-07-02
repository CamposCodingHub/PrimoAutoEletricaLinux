using System;
using System.Collections.Generic;
using System.IO;

namespace PrimoAutoEletricaAvalonia.Services;

public class SimulationService
{
    private readonly LocalDataService _dataService;

    public SimulationService(LocalDataService? dataService = null)
    {
        _dataService = dataService ?? new LocalDataService();
    }

    public void Run()
    {
        Console.WriteLine("[SIMULACAO] Iniciando fluxo de manipulação da aplicação...");
        Console.WriteLine($"[SIMULACAO] Banco local: {_dataService.DatabasePath}");

        var startupValue = DateTime.UtcNow.ToString("O");
        _dataService.WriteSetting("Startup", startupValue);
        Console.WriteLine($"[SIMULACAO] Registro de inicialização salvo: {startupValue}");

        var loadedValue = _dataService.ReadSetting("Startup");
        Console.WriteLine($"[SIMULACAO] Valor lido do banco: {loadedValue}");

        var routes = new List<string> { "PDV", "Estoque", "Orçamentos" };
        foreach (var route in routes)
        {
            _dataService.WriteSetting($"UltimaTela", route);
            Console.WriteLine($"[SIMULACAO] Navegando para módulo: {route}");
        }

        var lastRoute = _dataService.ReadSetting("UltimaTela");
        Console.WriteLine($"[SIMULACAO] Último módulo persistido: {lastRoute}");

        if (File.Exists(_dataService.DatabasePath))
        {
            Console.WriteLine($"[SIMULACAO] Arquivo do banco encontrado: {_dataService.DatabasePath}");
        }

        Console.WriteLine("[SIMULACAO] Fluxo concluído com sucesso.");
    }
}
