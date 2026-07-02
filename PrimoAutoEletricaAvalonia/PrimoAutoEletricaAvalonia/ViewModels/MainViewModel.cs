using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PrimoAutoEletricaAvalonia.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private object? _currentView;

    public MainViewModel()
    {
        MenuItems = new ObservableCollection<MenuItemViewModel>
        {
            new("Dashboard", "Dashboard"),
            new("PDV", "PDV"),
            new("Estoque", "Estoque"),
            new("Orçamentos", "Orcamentos")
        };
    }

    public ObservableCollection<MenuItemViewModel> MenuItems { get; }

    public object? CurrentView
    {
        get => _currentView;
        set
        {
            _currentView = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public class MenuItemViewModel
{
    public MenuItemViewModel(string title, string route)
    {
        Title = title;
        Route = route;
    }

    public string Title { get; }
    public string Route { get; }
}
