using System;
using SalesSystem.Domain.Enums;

namespace SalesSystem.Domain.Entities;

public class SalePayment
{
    public Guid IdSalePayment { get; set; } =  Guid.NewGuid();
    
    public Guid SaleId { get; set; }
    public Sale Sale { get; set; } = null!;
    
    public PaymentMethod PaymentMethod { get; set; }
    public decimal Amount { get; set; }
    public decimal AmountReceived { get; set; }
    public DateTime CreatedAt { get; set; } =  DateTime.UtcNow;
}