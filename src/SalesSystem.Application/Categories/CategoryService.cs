using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Application.Auth;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Constants;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Application.Categories;

public class CategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly PermissionGuard _permissionGuard;

    public CategoryService(ICategoryRepository categoryRepository, PermissionGuard permissionGuard)
    {
        _categoryRepository = categoryRepository;
        _permissionGuard = permissionGuard;
    }

    public async Task<List<CategoryDto>> GetAllAsync(CancellationToken ct = default)
    {
        _permissionGuard.EnsurePermission(PermissionCodes.MenuProducts);

        var categories = await _categoryRepository.GetAllAsync(ct);
        return categories
            .Select(c => new CategoryDto(c.IdCategory, c.Description, c.IsActive, c.CreatedAt))
            .ToList();
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryRequest request, CancellationToken ct = default)
    {
        _permissionGuard.EnsurePermission(PermissionCodes.MenuProducts);

        var description = request.Description?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(description))
            throw new InvalidOperationException("Category description is required.");

        if (await _categoryRepository.DescriptionExistsAsync(description, ct: ct))
            throw new InvalidOperationException($"A category with description '{description}' already exists.");

        var category = new Category
        {
            Description = description,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _categoryRepository.AddAsync(category, ct);

        return new CategoryDto(category.IdCategory, category.Description, category.IsActive, category.CreatedAt);
    }

    public async Task UpdateAsync(UpdateCategoryRequest request, CancellationToken ct = default)
    {
        _permissionGuard.EnsurePermission(PermissionCodes.MenuProducts);

        var category = await _categoryRepository.GetByIdAsync(request.IdCategory, ct)
            ?? throw new KeyNotFoundException("Category not found.");

        var description = request.Description?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(description))
            throw new InvalidOperationException("Category description is required.");

        if (await _categoryRepository.DescriptionExistsAsync(description, excludeIdCategory: category.IdCategory, ct: ct))
            throw new InvalidOperationException($"Another category with description '{description}' already exists.");

        category.Description = description;
        await _categoryRepository.UpdateAsync(category, ct);
    }

    public async Task SetStatusAsync(Guid idCategory, bool isActive, CancellationToken ct = default)
    {
        _permissionGuard.EnsurePermission(PermissionCodes.MenuProducts);

        var category = await _categoryRepository.GetByIdAsync(idCategory, ct)
            ?? throw new KeyNotFoundException("Category not found.");

        if (isActive) category.Activate();
        else category.Deactivate();

        await _categoryRepository.UpdateAsync(category, ct);
    }

    public async Task DeleteOrDeactivateAsync(Guid idCategory, CancellationToken ct = default)
    {
        _permissionGuard.EnsurePermission(PermissionCodes.MenuProducts);

        var category = await _categoryRepository.GetByIdAsync(idCategory, ct)
            ?? throw new KeyNotFoundException("Category not found.");

        if (await _categoryRepository.HasProductsAsync(idCategory, ct))
        {
            category.Deactivate();
            await _categoryRepository.UpdateAsync(category, ct);
        }
        else
        {
            await _categoryRepository.DeleteAsync(category, ct);
        }
    }
}