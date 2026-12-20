using System;

namespace SalesSystem.Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public Guid RoleId { get; set; }
    public Role Role { get; set; } = null!;
    
    public void Activate() => IsActive = true;
    public void Deactivate()  => IsActive = false;
}