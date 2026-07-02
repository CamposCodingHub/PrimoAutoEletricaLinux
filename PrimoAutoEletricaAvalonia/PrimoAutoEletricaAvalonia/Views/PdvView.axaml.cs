using Avalonia.Controls;
using Avalonia.Interactivity;
using PrimoAutoEletricaAvalonia.Services;
using System;

namespace PrimoAutoEletricaAvalonia.Views;

public partial class PdvView : UserControl
{
    private readonly LocalDataService _dataService = new();

    public PdvView()
    {
        InitializeComponent();
    }

    private void SimularVendaClick(object? sender, RoutedEventArgs e)
    {
        var valor = 125.90m;
        _dataService.WriteSetting("UltimaVenda", $"{valor:0.00};{DateTime.UtcNow:O}");
        Console.WriteLine($"[PDV] Venda simulada registrada: {valor:0.00}");
    }
}
