using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Infrastructure.Persistence;

public static class DbSeeder
{
    public static readonly Guid AdminRoleId   = Guid.Parse("11111111-1111-1111-1111-111111111111");
    public static readonly Guid CashierRoleId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    public static async Task SeedUsersAsync(
        AppDbContext db,
        IPasswordHasher passwordHasher,
        CancellationToken cancellationToken = default)
    {
        if (await db.Users.AnyAsync(cancellationToken))
            return;

        var admin = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Administrador",
            Username = "admin",
            PasswordHash = passwordHasher.Hash("Admin123!"),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            RoleId = AdminRoleId
        };

        var cashier = new User
        {
            Id = Guid.NewGuid(),
            FullName = "Cajero Principal",
            Username = "cashier",
            PasswordHash = passwordHasher.Hash("Cashier123!"),
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            RoleId = CashierRoleId
        };

        db.Users.AddRange(admin, cashier);
        await db.SaveChangesAsync(cancellationToken);
    }
}