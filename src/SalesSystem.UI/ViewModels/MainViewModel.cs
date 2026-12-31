using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalesSystem.Application.Auth;
using SalesSystem.Application.Exceptions;
using SalesSystem.Application.Interfaces;
using SalesSystem.Application.Sales;
using SalesSystem.Domain.Constants;

namespace SalesSystem.UI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly ICurrentUserService _currentUser;
    private readonly AuthService _authService;
    private readonly PermissionGuard _permissionGuard;
    private readonly Action _onLogout;
    private readonly BarcodeParserService _barcodeParser;
    private readonly SaleService _saleService;

    public MainViewModel(
        ICurrentUserService currentUser,
        AuthService authService,
        PermissionGuard permissionGuard,
        Action onLogout,
        BarcodeParserService barcodeParser,
        SaleService saleService)
    {
        _currentUser = currentUser;
        _authService = authService;
        _permissionGuard = permissionGuard;
        _onLogout = onLogout;
        _barcodeParser = barcodeParser;
        _saleService = saleService;
    }

    public string RoleBannerTitle => _currentUser.RoleName == "Administrator"
        ? "Soy Admin"
        : "Soy Cajero";

    public string CurrentUserDisplay => $"{_currentUser.FullName} (@{_currentUser.Username})";
    public string CurrentRoleDisplay => _currentUser.RoleName ?? "Sin rol";

    public bool CanViewPos => _currentUser.HasPermission(PermissionCodes.MenuPos);
    public bool CanViewProducts => _currentUser.HasPermission(PermissionCodes.MenuProducts);
    public bool CanViewInventory => _currentUser.HasPermission(PermissionCodes.MenuInventory);
    public bool CanViewCashRegister => _currentUser.HasPermission(PermissionCodes.MenuCashRegister);
    public bool CanViewReports => _currentUser.HasPermission(PermissionCodes.MenuReports);
    public bool CanViewUsers => _currentUser.HasPermission(PermissionCodes.MenuUsers);
    public bool CanViewSecurity => _currentUser.HasPermission(PermissionCodes.MenuSecurity);

    public bool CanViewCosts => _currentUser.HasPermission(PermissionCodes.ActionViewCosts);

    [ObservableProperty]
    private string _feedbackMessage = string.Empty;
    
    [ObservableProperty]
    private ObservableObject? _currentPage;

    [RelayCommand]
    private void OpenPos()
    {
        CurrentPage = new PosViewModel(_barcodeParser, _saleService);
    }

    [RelayCommand]
    private void TryVoidSale()
    {
        try
        {
            _permissionGuard.EnsurePermission(PermissionCodes.ActionVoidSale);
            FeedbackMessage = "Acción permitida: Venta anulada (validado en Application).";
        }
        catch (ForbiddenAccessException ex)
        {
            FeedbackMessage = $"BLOQUEADO: {ex.Message}";
        }
    }

    [RelayCommand]
    private void Logout()
    {
        _authService.Logout();
        _onLogout();
    }
}