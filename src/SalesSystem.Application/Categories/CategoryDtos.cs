using System;

namespace SalesSystem.Application.Categories;

public record CategoryDto(
    Guid IdCategory,
    string Description,
    bool IsActive,
    DateTime CreatedAt);

public record CreateCategoryRequest(string Description);

public record UpdateCategoryRequest(Guid IdCategory, string Description);