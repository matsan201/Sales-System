using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalesSystem.Application.Auth;

namespace SalesSystem.UI.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly AuthService _authService;
    private readonly Action _onLoginSuccess;
    
    [ObservableProperty]
    private string _username = string.Empty;
    
    [ObservableProperty]
    private string _password = string.Empty;
    
    [ObservableProperty]
    private string? _errorMessage;
    
    [ObservableProperty]
    private bool _isBusy;
    
    public LoginViewModel(AuthService authService, Action onLoginSuccess)
    {
        _authService = authService;
        _onLoginSuccess = onLoginSuccess;
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if(IsBusy) return;

        ErrorMessage = null;
        IsBusy = true;

        try
        {
            var result = await _authService.LoginAsync(new LoginRequest(Username, Password));
            if (result.Succeeded)
            {
                Password = string.Empty;
                _onLoginSuccess();
            }
            else
            {
                ErrorMessage = result.ErrorMessage;
                Password = string.Empty;
            }
        }
        finally
        {
            IsBusy = false;    
        }
    }
}