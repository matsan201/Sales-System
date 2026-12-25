using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Application.Auth;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Constants;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Application.Products;

public class ProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly PermissionGuard _permissionGuard;
    private readonly ICurrentUserService _currentUser;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        PermissionGuard permissionGuard,
        ICurrentUserService currentUser)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _permissionGuard = permissionGuard;
        _currentUser = currentUser;
    }

    public async Task<List<ProductDto>> GetAllAsync(CancellationToken ct = default)
    {
        _permissionGuard.EnsurePermission(PermissionCodes.MenuProducts);

        var canViewCosts = _currentUser.HasPermission(PermissionCodes.ActionViewCosts);
        var products = await _productRepository.GetAllAsync(ct);

        return products.Select(p => MapToDto(p, canViewCosts)).ToList();
    }

    public async Task<ProductDto> CreateAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        _permissionGuard.EnsurePermission(PermissionCodes.MenuProducts);

        var code = request.Code?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(code))
            throw new InvalidOperationException("Product barcode (Code) is required.");

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new InvalidOperationException("Product name is required.");

        if (await _productRepository.CodeExistsAsync(code, ct: ct))
            throw new InvalidOperationException($"A product with barcode '{code}' already exists.");

        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, ct)
            ?? throw new KeyNotFoundException("Selected category was not found.");

        if (!category.IsActive)
            throw new InvalidOperationException("Cannot assign a product to an inactive category.");

        var product = new Product
        {
            Code = code,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim() ?? string.Empty,
            CategoryId = request.CategoryId,
            UnitType = request.UnitType,
            Stock = request.InitialStock,
            MinimumStock = request.MinimumStock,
            Status = true,
            RegistrationDate = DateTime.UtcNow
        };

        ApplyPricing(product, request.PurchasePrice, request.ProfitMargin, request.SalePrice);

        await _productRepository.AddAsync(product, ct);
        product.Category = category;

        return MapToDto(product, _currentUser.HasPermission(PermissionCodes.ActionViewCosts));
    }

    public async Task UpdateAsync(UpdateProductRequest request, CancellationToken ct = default)
    {
        _permissionGuard.EnsurePermission(PermissionCodes.MenuProducts);

        var product = await _productRepository.GetByIdAsync(request.IdProduct, ct)
            ?? throw new KeyNotFoundException("Product not found.");

        var code = request.Code?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(code))
            throw new InvalidOperationException("Product barcode (Code) is required.");

        if (await _productRepository.CodeExistsAsync(code, excludeIdProduct: product.IdProduct, ct: ct))
            throw new InvalidOperationException($"Another product with barcode '{code}' already exists.");

        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, ct)
            ?? throw new KeyNotFoundException("Selected category was not found.");

        product.Code = code;
        product.Name = request.Name.Trim();
        product.Description = request.Description?.Trim() ?? string.Empty;
        product.CategoryId = category.IdCategory;
        product.UnitType = request.UnitType;
        product.Stock = request.Stock;
        product.MinimumStock = request.MinimumStock;

        ApplyPricing(product, request.PurchasePrice, request.ProfitMargin, request.SalePrice);

        await _productRepository.UpdateAsync(product, ct);
    }

    public async Task SetStatusAsync(Guid idProduct, bool status, CancellationToken ct = default)
    {
        _permissionGuard.EnsurePermission(PermissionCodes.MenuProducts);

        var product = await _productRepository.GetByIdAsync(idProduct, ct)
            ?? throw new KeyNotFoundException("Product not found.");

        if (status) product.Activate();
        else product.Deactivate();

        await _productRepository.UpdateAsync(product, ct);
    }

    public async Task DeleteOrDeactivateAsync(Guid idProduct, CancellationToken ct = default)
    {
        _permissionGuard.EnsurePermission(PermissionCodes.MenuProducts);

        var product = await _productRepository.GetByIdAsync(idProduct, ct)
            ?? throw new KeyNotFoundException("Product not found.");

        if (await _productRepository.HasHistoryAsync(idProduct, ct))
        {
            product.Deactivate();
            await _productRepository.UpdateAsync(product, ct);
        }
        else
        {
            await _productRepository.DeleteAsync(product, ct);
        }
    }

    private static void ApplyPricing(Product product, decimal purchasePrice, decimal? profitMargin, decimal? salePrice)
    {
        if (profitMargin.HasValue)
            product.CalculateSalePriceFromMargin(purchasePrice, profitMargin.Value);
        else if (salePrice.HasValue)
            product.CalculateMarginFromSalePrice(purchasePrice, salePrice.Value);
        else
            throw new InvalidOperationException("Either ProfitMargin or SalePrice must be provided.");
    }

    private static ProductDto MapToDto(Product p, bool canViewCosts) => new(
        p.IdProduct,
        p.Code,
        p.Name,
        p.Description,
        p.CategoryId,
        p.Category?.Description ?? string.Empty,
        p.UnitType,
        p.Stock,
        p.MinimumStock,
        canViewCosts ? p.PurchasePrice : null,
        canViewCosts ? p.ProfitMargin : null,
        p.SalePrice,
        p.Status,
        p.RegistrationDate);
    
    public async Task<List<ProductDto>> SearchAsync(ProductSearchRequest request, CancellationToken ct = default)
    {
        
        var canViewCosts = _currentUser.HasPermission(PermissionCodes.ActionViewCosts);
        var products = await _productRepository.SearchAsync(
            request.Query?.Trim(),
            request.CategoryId,
            request.Status,
            ct);

        return products.Select(p => MapToDto(p, canViewCosts)).ToList();
    }
    
    public async Task<MassPriceUpdatePreviewDto> PreviewMassPriceUpdateAsync(
        MassPriceUpdateRequest request,
        CancellationToken ct = default)
    {
        _permissionGuard.EnsurePermission(PermissionCodes.MenuProducts);

        if (request.Percentage == 0)
            throw new InvalidOperationException("Percentage must be different from zero.");

        if (request.RoundToMultiple.HasValue && request.RoundToMultiple.Value <= 0)
            throw new InvalidOperationException("Rounding multiple must be greater than zero.");

        var category = await _categoryRepository.GetByIdAsync(request.CategoryId, ct)
            ?? throw new KeyNotFoundException("Category not found.");

        var products = await _productRepository.GetByCategoryAsync(
            request.CategoryId,
            request.SelectedProductIds,
            ct);

        var items = products.Select(p =>
    {
        var newPrice = CalculateAdjustedPrice(p.SalePrice, request.Percentage, request.RoundToMultiple);
        return new PricePreviewItemDto(
            p.IdProduct,
            p.Code,
            p.Name,
            p.SalePrice,
            newPrice,
            newPrice - p.SalePrice);
    }).ToList();

    return new MassPriceUpdatePreviewDto(
        category.IdCategory,
        category.Description,
        request.Percentage,
        request.RoundToMultiple,
        items);
    }

    public async Task<int> ApplyMassPriceUpdateAsync(
        MassPriceUpdateRequest request,
        CancellationToken ct = default)
    {
        _permissionGuard.EnsurePermission(PermissionCodes.MenuProducts);

        if (request.Percentage == 0)
            throw new InvalidOperationException("Percentage must be different from zero.");

        if (request.RoundToMultiple.HasValue && request.RoundToMultiple.Value <= 0)
            throw new InvalidOperationException("Rounding multiple must be greater than zero.");

        var products = await _productRepository.GetByCategoryAsync(
            request.CategoryId,
            request.SelectedProductIds,
            ct);

        if (products.Count == 0)
            return 0;

        foreach (var product in products)
        {
            var newPrice = CalculateAdjustedPrice(product.SalePrice, request.Percentage, request.RoundToMultiple);
            if (newPrice < 0)
                throw new InvalidOperationException($"New sale price cannot be negative for product '{product.Name}'.");

            product.CalculateMarginFromSalePrice(product.PurchasePrice, newPrice);
        }

        await _productRepository.UpdatePricesInTransactionAsync(products, ct);
        return products.Count;
    }

    private static decimal CalculateAdjustedPrice(decimal currentPrice, decimal percentage, decimal? roundToMultiple)
    {
        var adjusted = currentPrice * (1 + (percentage / 100m));

        if (roundToMultiple.HasValue)
        {
            var multiple = roundToMultiple.Value;
            adjusted = Math.Round(adjusted / multiple, 0, MidpointRounding.AwayFromZero) * multiple;
        } 

        return decimal.Round(adjusted, 2);
    }
}