using Avalonia.Controls;
using Avalonia.Interactivity;
using PrimoAutoEletricaAvalonia.ViewModels;
using PrimoAutoEletricaAvalonia.Views;
using System;

namespace PrimoAutoEletricaAvalonia;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();
        _viewModel = new MainViewModel();
        DataContext = _viewModel;
        _viewModel.CurrentView = new LoadingStateView();
        Loaded += OnLoaded;
    }

    private void OnLoaded(object? sender, RoutedEventArgs e)
    {
        Title = $"Primo Auto Eletrica - Migração Linux ({DateTime.Now:dd/MM/yyyy HH:mm})";
        _viewModel.CurrentView = new PdvView();
    }

    public void OnMenuClick(object? sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string route)
        {
            switch (route)
            {
                case "PDV":
                    _viewModel.CurrentView = new PdvView();
                    break;
                case "Estoque":
                    _viewModel.CurrentView = new EstoqueView();
                    break;
                case "Orcamentos":
                    _viewModel.CurrentView = new OrcamentosView();
                    break;
                default:
                    _viewModel.CurrentView = new PdvView();
                    break;
            }
        }
    }
}