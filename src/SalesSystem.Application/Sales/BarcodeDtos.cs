using System;
using SalesSystem.Application.Products;

namespace SalesSystem.Application.Sales;

public enum ScaleBarcodeMode
{
    Weight = 1, // e.g. 00450 -> 0.450 kg
    Amount = 2  // e.g. 04500 -> $4500.00
}

public class BarcodeParserOptions
{
    public string[] WeighablePrefixes { get; set; } = { "20", "21" };
    public int PrefixLength { get; set; } = 2;
    public int PluLength { get; set; } = 5;     
    public int ValueLength { get; set; } = 5;   
    public ScaleBarcodeMode Mode { get; set; } = ScaleBarcodeMode.Weight;
    public decimal WeightDivisor { get; set; } = 1000m; 
    public decimal AmountDivisor { get; set; } = 1m;    
}

public record ParsedBarcodeResult(
    bool Succeeded,
    string RawBarcode,
    string ProductCode,
    decimal Quantity,
    decimal? EmbeddedAmount,
    bool IsWeighable,
    ProductLookupDto? Product = null,
    string? ErrorMessage = null)
{
    public static ParsedBarcodeResult Failure(string rawBarcode, string productCode, bool isWeighable, string errorMessage)
        => new(false, rawBarcode, productCode, 0m, null, isWeighable, null, errorMessage);
}

public record ProductLookupDto(
    Guid IdProduct,
    string Code,
    string Name,
    decimal SalePrice,
    decimal Stock,
    bool Status);