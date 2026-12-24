using System;
using SalesSystem.Domain.Enums;

namespace SalesSystem.Domain.Entities;

public class Product
{
    public Guid IdProduct { get; set; } = Guid.NewGuid();
    public string Code { get; set; } = string.Empty; // Unique barcode
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public ProductUnitType UnitType { get; set; } = ProductUnitType.Unit;

    public decimal Stock { get; set; }
    public decimal MinimumStock { get; set; }

    public decimal PurchasePrice { get; set; }
    public decimal ProfitMargin { get; set; }
    public decimal SalePrice { get; set; }

    public bool Status { get; set; } = true; // true = active, false = logical delete
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

    public void Activate() => Status = true;
    public void Deactivate() => Status = false;

    public void CalculateSalePriceFromMargin(decimal purchasePrice, decimal profitMargin)
    {
        if (purchasePrice < 0)
            throw new InvalidOperationException("Purchase price cannot be negative.");
        if (profitMargin < 0)
            throw new InvalidOperationException("Profit margin cannot be negative.");

        PurchasePrice = decimal.Round(purchasePrice, 2);
        ProfitMargin = decimal.Round(profitMargin, 2);
        SalePrice = decimal.Round(PurchasePrice * (1 + (ProfitMargin / 100m)), 2);
    }

    public void CalculateMarginFromSalePrice(decimal purchasePrice, decimal salePrice)
    {
        if (purchasePrice < 0 || salePrice < 0)
            throw new InvalidOperationException("Prices cannot be negative.");

        PurchasePrice = decimal.Round(purchasePrice, 2);
        SalePrice = decimal.Round(salePrice, 2);
        ProfitMargin = PurchasePrice == 0
            ? 0
            : decimal.Round(((SalePrice - PurchasePrice) / PurchasePrice) * 100m, 2);
    }
}