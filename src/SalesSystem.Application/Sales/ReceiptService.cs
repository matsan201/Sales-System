using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Application.Sales;

public class ReceiptService
{
    private readonly ISaleRepository _saleRepository;
    private readonly ReceiptPrinterOptions _options;

    public ReceiptService(
        ISaleRepository saleRepository,
        ReceiptPrinterOptions? options = null)
    {
        _saleRepository = saleRepository;
        _options = options ?? new ReceiptPrinterOptions();
    }

    public async Task<ReceiptDto> GetBySaleIdAsync(Guid saleId, CancellationToken ct = default)
    {
        var sale = await _saleRepository.GetByIdWithDetailsAsync(saleId, ct)
            ?? throw new KeyNotFoundException($"Sale '{saleId}' was not found.");

        return MapToReceiptDto(sale);
    }

    public async Task<ReceiptDto> GetByTicketNumberAsync(string ticketNumber, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(ticketNumber))
            throw new InvalidOperationException("Ticket number is required.");

        var sale = await _saleRepository.GetByTicketNumberAsync(ticketNumber.Trim(), ct)
            ?? throw new KeyNotFoundException($"Ticket '{ticketNumber}' was not found.");

        return MapToReceiptDto(sale);
    }

    private ReceiptDto MapToReceiptDto(Sale sale)
    {
        var items = sale.Items
            .Where(i => !i.IsVoided)
            .Select(i => new ReceiptItemDto(
                i.ProductCode,
                i.ProductName,
                i.Quantity,
                i.UnitPrice,
                i.Subtotal))
            .ToList();

        var payments = sale.Payments
            .Select(p => new ReceiptPaymentDto(
                p.PaymentMethod,
                p.Amount,
                p.AmountReceived))
            .ToList();

        return new ReceiptDto(
            IdSale: sale.IdSale,
            TicketNumber: sale.TicketNumber,
            CreatedAt: sale.CreatedAt,
            CashierName: sale.User?.FullName ?? sale.User?.Username ?? "Unknown",
            MerchantName: _options.MerchantName,
            MerchantAddress: _options.MerchantAddress,
            MerchantTaxId: _options.MerchantTaxId,
            Subtotal: sale.Subtotal,
            DiscountPercentage: sale.DiscountPercentage,
            DiscountAmount: sale.DiscountAmount,
            SurchargePercentage: sale.SurchargePercentage,
            SurchargeAmount: sale.SurchargeAmount,
            Total: sale.Total,
            ChangeDue: sale.ChangeDue,
            Status: sale.Status,
            Items: items,
            Payments: payments,
            FooterMessage: _options.FooterMessage);
    }
}