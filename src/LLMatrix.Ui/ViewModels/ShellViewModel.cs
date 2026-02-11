using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace LLMatrix.Ui.ViewModels;

public partial class ShellViewModel : ObservableObject
{
    [ObservableProperty]
    private object? _currentPanel;

    [ObservableProperty]
    private string _title = "Linglong Matrix Shell";

    public ShellViewModel()
    {
        // Default panel
        CurrentPanel = new PlaceholderViewModel("Welcome to Linglong Matrix");
    }

    [RelayCommand]
    public void Navigate(string destination)
    {
        CurrentPanel = new PlaceholderViewModel($"Panel: {destination}");
    }
}

public partial class PlaceholderViewModel : ObservableObject
{
    [ObservableProperty]
    private string _message;

    public PlaceholderViewModel(string message)
    {
        Message = message;
    }
}
