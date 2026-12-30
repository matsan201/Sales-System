using System;
using System.Collections.Generic;
using SalesSystem.Domain.Enums;

namespace SalesSystem.Application.Sales;

public record SaleItemRequest(
    Guid ProductId,
    decimal Quantity);

public record SalePaymentRequest(
    PaymentMethod PaymentMethod,
    decimal Amount,          
    decimal AmountReceived); 

public record CreateSaleRequest(
    List<SaleItemRequest> Items,
    List<SalePaymentRequest> Payments,
    decimal DiscountPercentage = 0m,
    decimal SurchargePercentage = 0m,
    Guid? CustomerId = null);

public record SaleItemResultDto(
    Guid ProductId,
    string ProductCode,
    string ProductName,
    decimal Quantity,
    decimal UnitPrice,
    decimal Subtotal);

public record SalePaymentResultDto(
    PaymentMethod PaymentMethod,
    decimal Amount,
    decimal AmountReceived);

public record SaleResultDto(
    Guid IdSale,
    string TicketNumber,
    decimal Subtotal,
    decimal DiscountPercentage,
    decimal SurchargePercentage,
    decimal DiscountAmount,
    decimal SurchargeAmount,
    decimal Total,
    decimal ChangeDue,
    SaleStatus Status,
    DateTime CreatedAt,
    List<SaleItemResultDto> Items,
    List<SalePaymentResultDto> Payments);
    
public record VoidSaleRequest(
    Guid SaleId,
    string VoidReason);

public record VoidSaleItemRequest(
    Guid SaleId,
    Guid SaleItemId,
    string VoidReason);    