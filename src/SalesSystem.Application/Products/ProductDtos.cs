using System;
using SalesSystem.Domain.Enums;

namespace SalesSystem.Application.Products;

public record ProductDto(
    Guid IdProduct,
    string Code,
    string Name,
    string Description,
    Guid CategoryId,
    string CategoryDescription,
    ProductUnitType UnitType,
    decimal Stock,
    decimal MinimumStock,
    decimal? PurchasePrice, 
    decimal? ProfitMargin, 
    decimal SalePrice,
    bool Status,
    DateTime RegistrationDate);

public record CreateProductRequest(
    string Code,
    string Name,
    string Description,
    Guid CategoryId,
    ProductUnitType UnitType,
    decimal InitialStock,
    decimal MinimumStock,
    decimal PurchasePrice,
    decimal? ProfitMargin,
    decimal? SalePrice);

public record UpdateProductRequest(
    Guid IdProduct,
    string Code,
    string Name,
    string Description,
    Guid CategoryId,
    ProductUnitType UnitType,
    decimal Stock,
    decimal MinimumStock,
    decimal PurchasePrice,
    decimal? ProfitMargin,
    decimal? SalePrice);
    
public record ProductSearchRequest(
    string? Query = null,      
    Guid? CategoryId = null,
    bool? Status = null);
    
    
public record MassPriceUpdateRequest(
    Guid CategoryId,
    decimal Percentage,         
    decimal? RoundToMultiple = null, 
    List<Guid>? SelectedProductIds = null);

public record PricePreviewItemDto(
    Guid IdProduct,
    string Code,
    string Name,
    decimal CurrentSalePrice,
    decimal NewSalePrice,
    decimal Difference);

public record MassPriceUpdatePreviewDto(
    Guid CategoryId,
    string CategoryDescription,
    decimal Percentage,
    decimal? RoundToMultiple,
    List<PricePreviewItemDto> Items);