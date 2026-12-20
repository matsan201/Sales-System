using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesSystem.Domain.Constants;
using SalesSystem.Domain.Entities;
using SalesSystem.Domain.Enums;

namespace SalesSystem.Infrastructure.Persistence.Configurations;

public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public static readonly Guid MenuPosId = Guid.Parse("a0000000-0000-0000-0000-000000000001");
    public static readonly Guid MenuProductsId = Guid.Parse("a0000000-0000-0000-0000-000000000002");
    public static readonly Guid MenuInventoryId = Guid.Parse("a0000000-0000-0000-0000-000000000003");
    public static readonly Guid MenuCashRegisterId = Guid.Parse("a0000000-0000-0000-0000-000000000004");
    public static readonly Guid MenuReportsId = Guid.Parse("a0000000-0000-0000-0000-000000000005");
    public static readonly Guid MenuUsersId = Guid.Parse("a0000000-0000-0000-0000-000000000006");
    public static readonly Guid MenuSecurityId = Guid.Parse("a0000000-0000-0000-0000-000000000007");

    public static readonly Guid ActionVoidSaleId = Guid.Parse("b0000000-0000-0000-0000-000000000001");
    public static readonly Guid ActionApplyDiscountId = Guid.Parse("b0000000-0000-0000-0000-000000000002");
    public static readonly Guid ActionViewCostsId = Guid.Parse("b0000000-0000-0000-0000-000000000003");
    public static readonly Guid ActionCloseCashRegisterId = Guid.Parse("b0000000-0000-0000-0000-000000000004");

    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("Permissions");
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.Code).IsRequired().HasMaxLength(80);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Description).IsRequired().HasMaxLength(250);

        builder.HasIndex(p => p.Code).IsUnique();

        builder.HasData(
            new Permission { Id = MenuPosId, Code = PermissionCodes.MenuPos, Name = "Point of Sale", Description = "Access to POS screen", Type = PermissionType.Menu },
            new Permission { Id = MenuProductsId, Code = PermissionCodes.MenuProducts, Name = "Products", Description = "Access to products catalog", Type = PermissionType.Menu },
            new Permission { Id = MenuInventoryId, Code = PermissionCodes.MenuInventory, Name = "Inventory", Description = "Access to stock/inventory screen", Type = PermissionType.Menu },
            new Permission { Id = MenuCashRegisterId, Code = PermissionCodes.MenuCashRegister, Name = "Cash Register", Description = "Access to cash register screen", Type = PermissionType.Menu },
            new Permission { Id = MenuReportsId, Code = PermissionCodes.MenuReports, Name = "Reports", Description = "Access to reports screen", Type = PermissionType.Menu },
            new Permission { Id = MenuUsersId, Code = PermissionCodes.MenuUsers, Name = "Users", Description = "Access to user management screen", Type = PermissionType.Menu },
            new Permission { Id = MenuSecurityId, Code = PermissionCodes.MenuSecurity, Name = "Security", Description = "Access to roles & permissions screen", Type = PermissionType.Menu },

            // Critical Actions
            new Permission { Id = ActionVoidSaleId, Code = PermissionCodes.ActionVoidSale, Name = "Void Sale", Description = "Cancel/void a sale", Type = PermissionType.CriticalAction },
            new Permission { Id = ActionApplyDiscountId, Code = PermissionCodes.ActionApplyDiscount, Name = "Apply Discount", Description = "Apply manual discounts", Type = PermissionType.CriticalAction },
            new Permission { Id = ActionViewCostsId, Code = PermissionCodes.ActionViewCosts, Name = "View Costs", Description = "See product cost prices and margins", Type = PermissionType.CriticalAction },
            new Permission { Id = ActionCloseCashRegisterId, Code = PermissionCodes.ActionCloseCashRegister, Name = "Close Cash Register", Description = "Perform cash register closure", Type = PermissionType.CriticalAction }
        );
    }
}