using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Application.Interfaces;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid idProduct, CancellationToken cancellationToken = default);
    Task<Product?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<List<Product>> GetAllAsync(CancellationToken ct = default);
    Task<bool> CodeExistsAsync(string code, Guid? excludeIdProduct = null, CancellationToken ct = default);
    Task<bool> HasHistoryAsync(Guid idProduct, CancellationToken ct = default);
    Task AddAsync(Product product, CancellationToken ct = default);
    Task UpdateAsync(Product product, CancellationToken ct = default);
    Task DeleteAsync(Product product, CancellationToken ct = default);
    Task<List<Product>> SearchAsync(
        string? query,
        Guid? categoryId,
        bool? status,
        CancellationToken ct = default);
    
    Task<List<Product>> GetByCategoryAsync(
        Guid categoryId,
        IEnumerable<Guid>? selectedProductIds = null,
        CancellationToken ct = default);

    Task UpdatePricesInTransactionAsync(
        List<Product> products,
        CancellationToken ct = default);
}