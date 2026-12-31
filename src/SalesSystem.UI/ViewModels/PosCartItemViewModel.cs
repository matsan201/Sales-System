using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SalesSystem.UI.ViewModels;

public partial class PosCartItemViewModel : ObservableObject
{
    public Guid ProductId { get; }
    public string Code { get; }
    public string Description { get; }
    public decimal UnitPrice { get; }
    public bool IsWeighable { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Subtotal))]
    private decimal _quantity;

    public decimal Subtotal => decimal.Round(UnitPrice * Quantity, 2);

    public PosCartItemViewModel(
        Guid productId,
        string code,
        string description,
        decimal unitPrice,
        decimal quantity,
        bool isWeighable)
    {
        ProductId = productId;
        Code = code;
        Description = description;
        UnitPrice = unitPrice;
        IsWeighable = isWeighable;
        _quantity = quantity;
    }
}