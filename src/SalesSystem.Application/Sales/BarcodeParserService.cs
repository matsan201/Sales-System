using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Application.Interfaces;

namespace SalesSystem.Application.Sales;

public class BarcodeParserService
{
    private readonly IProductRepository _productRepository;
    private readonly BarcodeParserOptions _options;

    public BarcodeParserService(
        IProductRepository productRepository,
        BarcodeParserOptions? options = null)
    {
        _productRepository = productRepository;
        _options = options ?? new BarcodeParserOptions();
    }

    public async Task<ParsedBarcodeResult> ParseAndResolveAsync(
        string? rawBarcode,
        CancellationToken ct = default)
    {
        var code = rawBarcode?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(code))
            return ParsedBarcodeResult.Failure(code, string.Empty, false, "Barcode cannot be empty.");

        var isWeighable = IsScaleBarcode(code);

        string productCode;
        decimal quantity = 1m;
        decimal? embeddedAmount = null;

        if (isWeighable)
        {
            productCode = code.Substring(_options.PrefixLength, _options.PluLength);
            var rawValueStr = code.Substring(_options.PrefixLength + _options.PluLength, _options.ValueLength);

            if (!decimal.TryParse(rawValueStr, out var rawValue) || rawValue <= 0)
            {
                return ParsedBarcodeResult.Failure(
                    code,
                    productCode,
                    true,
                    $"Invalid weight/amount value in scale barcode '{code}'.");
            }

            if (_options.Mode == ScaleBarcodeMode.Weight)
            {
                quantity = decimal.Round(rawValue / _options.WeightDivisor, 3);
            }
            else
            {
                embeddedAmount = decimal.Round(rawValue / _options.AmountDivisor, 2);
            }
        }
        else
        {
            productCode = code;
        }

        var product = await _productRepository.GetByCodeAsync(productCode, ct);

        if (product is null)
        {
            return ParsedBarcodeResult.Failure(
                code,
                productCode,
                isWeighable,
                $"Product with code '{productCode}' was not found.");
        }

        if (!product.Status)
        {
            return ParsedBarcodeResult.Failure(
                code,
                productCode,
                isWeighable,
                $"Product '{product.Name}' is inactive and cannot be sold.");
        }

        if (isWeighable && embeddedAmount.HasValue)
        {
            if (product.SalePrice <= 0)
            {
                return ParsedBarcodeResult.Failure(
                    code,
                    productCode,
                    true,
                    $"Product '{product.Name}' has an invalid sale price.");
            }

            quantity = decimal.Round(embeddedAmount.Value / product.SalePrice, 3);
        }

        var dto = new ProductLookupDto(
            product.IdProduct,
            product.Code,
            product.Name,
            product.SalePrice,
            product.Stock,
            product.Status);

        return new ParsedBarcodeResult(
            Succeeded: true,
            RawBarcode: code,
            ProductCode: productCode,
            Quantity: quantity,
            EmbeddedAmount: embeddedAmount,
            IsWeighable: isWeighable,
            Product: dto,
            ErrorMessage: null);
    }

    private bool IsScaleBarcode(string code)
    {
        if (code.Length != 13 || !code.All(char.IsDigit))
            return false;

        return _options.WeighablePrefixes.Any(prefix =>
            code.StartsWith(prefix, StringComparison.Ordinal));
    }
}