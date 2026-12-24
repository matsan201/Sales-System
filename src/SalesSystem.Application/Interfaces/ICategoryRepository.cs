using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Application.Interfaces;

public interface ICategoryRepository
{
    Task<Category?> GetByIdAsync(Guid idCategory, CancellationToken ct = default);
    Task<List<Category>> GetAllAsync(CancellationToken ct = default);
    Task<bool> DescriptionExistsAsync(string description, Guid? excludeIdCategory = null, CancellationToken ct = default);
    Task<bool> HasProductsAsync(Guid idCategory, CancellationToken ct = default);
    Task AddAsync(Category category, CancellationToken ct = default);
    Task UpdateAsync(Category category, CancellationToken ct = default);
    Task DeleteAsync(Category category, CancellationToken ct = default);
}