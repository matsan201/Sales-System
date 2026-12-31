using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Infrastructure.Persistence.Configurations;

public class SaleItemConfiguration : IEntityTypeConfiguration<SaleItem>
{
    public void Configure(EntityTypeBuilder<SaleItem> builder)
    {
        builder.ToTable("sale_item");
        builder.HasKey(i => i.IdSaleItem);
        
        builder.Property(i => i.IdSaleItem).HasColumnName("IdSaleItem");
        builder.Property(i => i.SaleId).HasColumnName("SaleId").IsRequired();
        builder.Property(i => i.ProductId).HasColumnName("ProductId").IsRequired();
        
        builder.Property(i => i.ProductCode).HasColumnName("ProductCode").IsRequired().HasMaxLength(50);
        builder.Property(i => i.ProductName).HasColumnName("ProductName").IsRequired().HasMaxLength(150);
        builder.Property(i => i.Quantity).HasColumnName("Quantity").HasPrecision(18, 3).IsRequired();
        builder.Property(i => i.UnitPrice).HasColumnName("UnitPrice").HasPrecision(18, 2).IsRequired();
        builder.Property(i => i.PurchasePrice).HasColumnName("PurchasePrice").HasPrecision(18, 2).IsRequired();
        builder.Property(i => i.Subtotal).HasColumnName("Subtotal").HasPrecision(18, 2).IsRequired();
        
        builder.Property(i =>i.IsVoided).HasColumnName("IsVoided").IsRequired().HasDefaultValue(false);
        builder.Property(i => i.VoidReason).HasColumnName("VoidReason").HasMaxLength(300);
        builder.Property(i => i.VoidedAt).HasColumnName("VoidedAt");
        
        builder.HasOne(i => i.Sale)
            .WithMany(s => s.Items)
            .HasForeignKey(i => i.SaleId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(i => i.Product)
            .WithMany()
            .HasForeignKey(i => i.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}