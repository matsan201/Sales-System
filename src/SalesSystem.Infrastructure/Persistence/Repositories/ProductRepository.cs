using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Infrastructure.Persistence.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context) => _context = context;

    public Task<Product?> GetByIdAsync(Guid idProduct, CancellationToken ct = default) =>
        _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.IdProduct == idProduct, ct);

    public Task<Product?> GetByCodeAsync(string code, CancellationToken ct = default) =>
        _context.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Code == code, ct);

    public Task<List<Product>> GetAllAsync(CancellationToken ct = default) =>
        _context.Products.Include(p => p.Category).OrderBy(p => p.Name).ToListAsync(ct);

    public Task<bool> CodeExistsAsync(string code, Guid? excludeIdProduct = null, CancellationToken ct = default) =>
        _context.Products.AnyAsync(
            p => p.Code == code && (!excludeIdProduct.HasValue || p.IdProduct != excludeIdProduct.Value),
            ct);

    public Task<bool> HasHistoryAsync(Guid idProduct, CancellationToken ct = default)
    {
        return Task.FromResult(false);
    }

    public async Task AddAsync(Product product, CancellationToken ct = default)
    {
        await _context.Products.AddAsync(product, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Product product, CancellationToken ct = default)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Product product, CancellationToken ct = default)
    {
        _context.Products.Remove(product);
        await _context.SaveChangesAsync(ct);
    }
    
    public async Task<List<Product>> SearchAsync(
        string? query,
        Guid? categoryId,
        bool? status,
        CancellationToken ct = default)
    {
        var q = _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .AsQueryable();

        if (categoryId.HasValue)
            q = q.Where(p => p.CategoryId == categoryId.Value);

        if (status.HasValue)
            q = q.Where(p => p.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim();
            var termLower = term.ToLower();
            
            q = q.Where(p => p.Code == term || p.Name.ToLower().Contains(termLower));
        }

        return await q
            .OrderBy(p => p.Name)
            .ToListAsync(ct);
    }
    
    public async Task<List<Product>> GetByCategoryAsync(
        Guid categoryId,
        IEnumerable<Guid>? selectedProductIds = null,
        CancellationToken ct = default)
    {
        var query = _context.Products
            .Where(p => p.CategoryId == categoryId && p.Status);

        if (selectedProductIds != null)
        {
            var ids = selectedProductIds.Distinct().ToList();
            if (ids.Count > 0)
                query = query.Where(p => ids.Contains(p.IdProduct));
        }

        return await query
            .OrderBy(p => p.Name)
            .ToListAsync(ct);
    }

    public async Task UpdatePricesInTransactionAsync(
        List<Product> products,
        CancellationToken ct = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(ct);
        try
        {
            _context.Products.UpdateRange(products);
            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
        catch
        {
            await transaction.RollbackAsync(ct);
            throw;
        }
    }
}