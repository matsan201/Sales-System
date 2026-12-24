using System;

namespace SalesSystem.Domain.Entities;

public class Category
{
    public Guid IdCategory { get; set; } = Guid.NewGuid();
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public void Activate() => IsActive = true;
    public void Deactivate() => IsActive = false;
}