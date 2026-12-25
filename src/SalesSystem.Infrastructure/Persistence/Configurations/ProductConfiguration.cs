using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Infrastructure.Persistence.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");
        builder.HasKey(p => p.IdProduct);

        builder.Property(p => p.IdProduct).HasColumnName("IdProduct");
        builder.Property(p => p.Code).HasColumnName("Code").IsRequired().HasMaxLength(50);
        builder.Property(p => p.Name).HasColumnName("Name").IsRequired().HasMaxLength(150);
        builder.Property(p => p.Description).HasColumnName("Description").HasMaxLength(500);
        builder.Property(p => p.CategoryId).HasColumnName("CategoryId").IsRequired();
        builder.Property(p => p.UnitType).HasColumnName("UnitType").IsRequired();

        builder.Property(p => p.Stock).HasColumnName("Stock").HasPrecision(18, 3).IsRequired();
        builder.Property(p => p.MinimumStock).HasColumnName("MinimumStock").HasPrecision(18, 3).IsRequired();

        builder.Property(p => p.PurchasePrice).HasColumnName("PurchasePrice").HasPrecision(18, 2).IsRequired();
        builder.Property(p => p.ProfitMargin).HasColumnName("ProfitMargin").HasPrecision(8, 2).IsRequired();
        builder.Property(p => p.SalePrice).HasColumnName("SalePrice").HasPrecision(18, 2).IsRequired();

        builder.Property(p => p.Status).HasColumnName("Status").IsRequired().HasDefaultValue(true);
        builder.Property(p => p.RegistrationDate).HasColumnName("RegistrationDate").IsRequired();

        builder.HasIndex(p => p.Code).IsUnique();

        builder.HasOne(p => p.Category)
            .WithMany()
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}