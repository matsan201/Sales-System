using System;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Application.Sales;

namespace SalesSystem.Application.Interfaces;

public interface IReceiptPrinterService
{
    /// <summary>Formats a ReceiptDto into plain text adapted to 58 mm (32 chars) or 80 mm (48 chars).</summary>
    string FormatAsText(ReceiptDto receipt, ReceiptWidth? width = null);

    /// <summary>Generates raw ESC/POS command bytes (init, formatted text, feed, cut).</summary>
    byte[] GenerateEscPosBytes(ReceiptDto receipt, ReceiptWidth? width = null);

    /// <summary>Builds formatted receipt text directly from a persisted SaleId.</summary>
    Task<string> GenerateTextBySaleIdAsync(Guid saleId, ReceiptWidth? width = null, CancellationToken ct = default);
}