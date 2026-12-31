using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Application.Interfaces;
using SalesSystem.Application.Sales;
using SalesSystem.Domain.Enums;

namespace SalesSystem.Infrastructure.Printing;

public class EscPosReceiptPrinterService : IReceiptPrinterService
{
    private readonly ReceiptService _receiptService;
    private readonly ReceiptPrinterOptions _options;

    public EscPosReceiptPrinterService(
        ReceiptService receiptService,
        ReceiptPrinterOptions? options = null)
    {
        _receiptService = receiptService;
        _options = options ?? new ReceiptPrinterOptions();
    }

    public async Task<string> GenerateTextBySaleIdAsync(
        Guid saleId,
        ReceiptWidth? width = null,
        CancellationToken ct = default)
    {
        var receipt = await _receiptService.GetBySaleIdAsync(saleId, ct);
        return FormatAsText(receipt, width);
    }

    public string FormatAsText(ReceiptDto receipt, ReceiptWidth? width = null)
    {
        var maxCols = (int)(width ?? _options.DefaultWidth);
        var separator = new string('-', maxCols);
        var doubleSeparator = new string('=', maxCols);
        var sb = new StringBuilder();

        sb.AppendLine(Center(receipt.MerchantName, maxCols));
        if (!string.IsNullOrWhiteSpace(receipt.MerchantAddress))
            sb.AppendLine(Center(receipt.MerchantAddress, maxCols));
        if (!string.IsNullOrWhiteSpace(receipt.MerchantTaxId))
            sb.AppendLine(Center(receipt.MerchantTaxId, maxCols));
        sb.AppendLine(Center("COMPROBANTE NO FISCAL", maxCols));
        sb.AppendLine(doubleSeparator);

        sb.AppendLine(TwoColumns($"TICKET #{receipt.TicketNumber}", receipt.CreatedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm"), maxCols));
        sb.AppendLine($"Cajero: {Truncate(receipt.CashierName, maxCols - 8)}");
        if (receipt.Status == SaleStatus.Voided)
            sb.AppendLine(Center("*** ANULADO / VOIDED ***", maxCols));
        sb.AppendLine(separator);

        // Items
        sb.AppendLine(TwoColumns("DESCRIPCION", "SUBTOTAL", maxCols));
        sb.AppendLine(separator);

        foreach (var item in receipt.Items)
        {
            sb.AppendLine(Truncate(item.Name, maxCols));
            var qtyDetail = $"  {item.Quantity:0.###} x ${item.UnitPrice:N2}";
            var subtotalStr = $"${item.Subtotal:N2}";
            sb.AppendLine(TwoColumns(qtyDetail, subtotalStr, maxCols));
        }

        sb.AppendLine(separator);

        sb.AppendLine(TwoColumns("Subtotal:", $"${receipt.Subtotal:N2}", maxCols));

        if (receipt.DiscountAmount > 0)
            sb.AppendLine(TwoColumns($"Descuento ({receipt.DiscountPercentage:0.##}%):", $"-${receipt.DiscountAmount:N2}", maxCols));

        if (receipt.SurchargeAmount > 0)
            sb.AppendLine(TwoColumns($"Recargo ({receipt.SurchargePercentage:0.##}%):", $"+${receipt.SurchargeAmount:N2}", maxCols));

        sb.AppendLine(doubleSeparator);
        sb.AppendLine(TwoColumns("TOTAL:", $"${receipt.Total:N2}", maxCols));
        sb.AppendLine(doubleSeparator);

        sb.AppendLine("MEDIOS DE PAGO:");
        foreach (var pay in receipt.Payments)
        {
            var label = pay.PaymentMethod switch
            {
                PaymentMethod.Cash => "Efectivo",
                PaymentMethod.Debit => "Debito",
                PaymentMethod.Credit => "Credito",
                PaymentMethod.TransferQr => "Transf. / QR",
                _ => pay.PaymentMethod.ToString()
            };
            sb.AppendLine(TwoColumns($"  {label}", $"${pay.Amount:N2}", maxCols));
        }

        if (receipt.ChangeDue > 0)
            sb.AppendLine(TwoColumns("Vuelto:", $"${receipt.ChangeDue:N2}", maxCols));

        sb.AppendLine(separator);
        sb.AppendLine(Center(receipt.FooterMessage, maxCols));

        return sb.ToString();
    }

    public byte[] GenerateEscPosBytes(ReceiptDto receipt, ReceiptWidth? width = null)
    {
        var text = FormatAsText(receipt, width);
        var bytes = new List<byte>();

        bytes.AddRange(new byte[] { 0x1B, 0x40 });

        bytes.AddRange(Encoding.Latin1.GetBytes(text));

        bytes.AddRange(new byte[] { 0x0A, 0x0A, 0x0A, 0x0A });

        bytes.AddRange(new byte[] { 0x1D, 0x56, 0x01 });

        return bytes.ToArray();
    }

    private static string Center(string text, int width)
    {
        text = Truncate(text.Trim(), width);
        if (text.Length >= width) return text;
        var leftPadding = (width - text.Length) / 2;
        return new string(' ', leftPadding) + text;
    }

    private static string TwoColumns(string left, string right, int width)
    {
        var availableLeft = Math.Max(0, width - right.Length - 1);
        left = Truncate(left, availableLeft);
        var spaces = Math.Max(1, width - left.Length - right.Length);
        return left + new string(' ', spaces) + right;
    }

    private static string Truncate(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text) || maxLength <= 0) return string.Empty;
        return text.Length <= maxLength ? text : text[..maxLength];
    }
}