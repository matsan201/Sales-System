using System;

namespace SalesSystem.Domain.Entities;

public class SaleItem
{
    public Guid IdSaleItem { get; set; } = Guid.NewGuid();
    
    public Guid SaleId { get; set; }
    public Sale Sale { get; set; } = null!;
    
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    
    public string ProductCode { get; set; } = String.Empty;
    public string ProductName { get; set; } = String.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal PurchasePrice { get; set; }
    public decimal Subtotal { get; set; }
    
    public bool IsVoided { get; set; }
    public string? VoidReason { get; set; }
    public DateTime? VoidedAt { get; set; }
}