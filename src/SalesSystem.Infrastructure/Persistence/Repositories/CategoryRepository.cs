using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Infrastructure.Persistence.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context) => _context = context;

    public Task<Category?> GetByIdAsync(Guid idCategory, CancellationToken ct = default) =>
        _context.Categories.FirstOrDefaultAsync(c => c.IdCategory == idCategory, ct);

    public Task<List<Category>> GetAllAsync(CancellationToken ct = default) =>
        _context.Categories.OrderBy(c => c.Description).ToListAsync(ct);

    public Task<bool> DescriptionExistsAsync(string description, Guid? excludeIdCategory = null, CancellationToken ct = default) =>
        _context.Categories.AnyAsync(
            c => c.Description.ToLower() == description.ToLower()
                 && (!excludeIdCategory.HasValue || c.IdCategory != excludeIdCategory.Value),
            ct);

    public Task<bool> HasProductsAsync(Guid idCategory, CancellationToken ct = default) =>
        _context.Products.AnyAsync(p => p.CategoryId == idCategory, ct);

    public async Task AddAsync(Category category, CancellationToken ct = default)
    {
        await _context.Categories.AddAsync(category, ct);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Category category, CancellationToken ct = default)
    {
        _context.Categories.Update(category);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(Category category, CancellationToken ct = default)
    {
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync(ct);
    }
}