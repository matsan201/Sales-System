using System;
using System.Collections.Generic;
using SalesSystem.Domain.Enums;

namespace SalesSystem.Application.Sales;

public enum ReceiptWidth
{
    Mm58 = 32,
    Mm80 = 48  
}

public class ReceiptPrinterOptions
{
    public string MerchantName { get; set; } = "EL CHINO";
    public string MerchantAddress { get; set; } = "Sucursal Central";
    public string MerchantTaxId { get; set; } = "CUIT: 00-00000000-0";
    public ReceiptWidth DefaultWidth { get; set; } = ReceiptWidth.Mm80;
    public string FooterMessage { get; set; } = "Gracias por su compra!";
}

public record ReceiptItemDto(
    string Code,
    string Name,
    decimal Quantity,
    decimal UnitPrice,
    decimal Subtotal);

public record ReceiptPaymentDto(
    PaymentMethod PaymentMethod,
    decimal Amount,
    decimal AmountReceived);

public record ReceiptDto(
    Guid IdSale,
    string TicketNumber,
    DateTime CreatedAt,
    string CashierName,
    string MerchantName,
    string MerchantAddress,
    string MerchantTaxId,
    decimal Subtotal,
    decimal DiscountPercentage,
    decimal DiscountAmount,
    decimal SurchargePercentage,
    decimal SurchargeAmount,
    decimal Total,
    decimal ChangeDue,
    SaleStatus Status,
    List<ReceiptItemDto> Items,
    List<ReceiptPaymentDto> Payments,
    string FooterMessage);