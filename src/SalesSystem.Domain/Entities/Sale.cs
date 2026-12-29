using System;
using System.Collections.Generic;
using SalesSystem.Domain.Enums;

namespace SalesSystem.Domain.Entities;

public class Sale
{
    public Guid IdSale { get; set; } = Guid.NewGuid();
    public string TicketNumber { get; set; } =  string.Empty;
    
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    
    public Guid? CustomerId { get; set; }

    public decimal SubTotal { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal SurchargePercentage { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal SurchargeAmount { get; set; }
    public decimal Total  { get; set; }
    public decimal ChangeDue { get; set; }

    public SaleStatus Status { get; set; } = SaleStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public string? VoidReason { get; set; }
    public DateTime? VoidedAt { get; set; }
    public Guid? VoidedByUserId { get; set; }

    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();
    public ICollection<SalePayment> Payments { get; set; } = new List<SalePayment>();
}