using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SalesSystem.Application.Sales;

namespace SalesSystem.UI.ViewModels;

public partial class PosViewModel : ObservableObject
{
    private readonly BarcodeParserService _barcodeParser;
    private readonly SaleService _saleService;
    private readonly Action<decimal, ObservableCollection<PosCartItemViewModel>>? _onProceedToPayment;

    public PosViewModel(
        BarcodeParserService barcodeParser,
        SaleService saleService,
        Action<decimal, ObservableCollection<PosCartItemViewModel>>? onProceedToPayment = null)
    {
        _barcodeParser = barcodeParser;
        _saleService = saleService;
        _onProceedToPayment = onProceedToPayment;
    }

    public ObservableCollection<PosCartItemViewModel> CartItems { get; } = new();

    [ObservableProperty]
    private string _barcodeInput = string.Empty;

    [ObservableProperty]
    private PosCartItemViewModel? _selectedItem;

    [ObservableProperty]
    private string _statusMessage = "-- Esperando escaneo --";

    [ObservableProperty]
    private bool _hasError;

    public decimal TotalToPay => CartItems.Sum(i => i.Subtotal);
    public bool IsCartEmpty => CartItems.Count == 0;

    [RelayCommand]
    private async Task ScanOrSearchAsync()
    {
        var raw = BarcodeInput?.Trim();
        if (string.IsNullOrWhiteSpace(raw))
            return;

        HasError = false;
        var result = await _barcodeParser.ParseAndResolveAsync(raw);

        if (!result.Succeeded || result.Product is null)
        {
            HasError = true;
            StatusMessage = result.ErrorMessage ?? "Producto no encontrado.";
            BarcodeInput = string.Empty;
            return;
        }

        var existing = CartItems.FirstOrDefault(i => i.ProductId == result.Product.IdProduct);
        if (existing is not null)
        {
            existing.Quantity = decimal.Round(existing.Quantity + result.Quantity, 3);
        }
        else
        {
            var newItem = new PosCartItemViewModel(
                result.Product.IdProduct,
                result.Product.Code,
                result.Product.Name,
                result.Product.SalePrice,
                result.Quantity,
                result.IsWeighable);

            CartItems.Add(newItem);
            SelectedItem = newItem;
        }

        BarcodeInput = string.Empty;
        StatusMessage = $"Agregado: {result.Product.Name} ({result.Quantity:0.###})";
        NotifyTotalsChanged();
    }

    [RelayCommand]
    private void QuickDepartment(string departmentName)
    {
        HasError = false;
        StatusMessage = $"Filtro rápido seleccionado: {departmentName}";
    }

    [RelayCommand]
    private void ProcessPayment()
    {
        if (CartItems.Count == 0)
        {
            HasError = true;
            StatusMessage = "Agregá al menos un producto antes de cobrar.";
            return;
        }

        HasError = false;
        StatusMessage = $"Iniciando cobro por ${TotalToPay:N0}...";
        _onProceedToPayment?.Invoke(TotalToPay, CartItems);
    }

    [RelayCommand]
    private void SuspendTransaction()
    {
        if (CartItems.Count == 0)
        {
            HasError = true;
            StatusMessage = "No hay ítems en el carrito para suspender.";
            return;
        }

        HasError = false;
        StatusMessage = $"Ticket suspendido ({CartItems.Count} ítems).";
        CartItems.Clear();
        NotifyTotalsChanged();
    }

    [RelayCommand]
    private void VoidSelectedItem()
    {
        if (SelectedItem is null)
        {
            HasError = true;
            StatusMessage = "Seleccioná un ítem del carrito para anular.";
            return;
        }

        var removedName = SelectedItem.Description;
        CartItems.Remove(SelectedItem);
        SelectedItem = CartItems.LastOrDefault();

        HasError = false;
        StatusMessage = $"Ítem anulado: {removedName}";
        NotifyTotalsChanged();
    }

    [RelayCommand]
    private void CancelSale()
    {
        CartItems.Clear();
        SelectedItem = null;
        BarcodeInput = string.Empty;
        HasError = false;
        StatusMessage = "-- Venta cancelada. Esperando escaneo --";
        NotifyTotalsChanged();
    }

    private void NotifyTotalsChanged()
    {
        OnPropertyChanged(nameof(TotalToPay));
        OnPropertyChanged(nameof(IsCartEmpty));
    }
}