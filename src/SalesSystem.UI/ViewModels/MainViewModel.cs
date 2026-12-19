using CommunityToolkit.Mvvm.ComponentModel;

namespace SalesSystem.UI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private string _greeting = "Welcome to Avalonia!";
}