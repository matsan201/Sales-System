using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Infrastructure.Persistence.Configurations;

public class SalePaymentConfiguration : IEntityTypeConfiguration<SalePayment>
{
    public void Configure(EntityTypeBuilder<SalePayment> builder)
    {
        builder.ToTable("sale_payments");
        builder.HasKey(p => p.IdSalePayment);

        builder.Property(p => p.IdSalePayment).HasColumnName("IdSalePayment");
        builder.Property(p => p.SaleId).HasColumnName("SaleId").IsRequired();
        builder.Property(p => p.PaymentMethod).HasColumnName("PaymentMethod").IsRequired();
        builder.Property(p => p.Amount).HasColumnName("Amount").HasPrecision(18, 2).IsRequired();
        builder.Property(p => p.AmountReceived).HasColumnName("AmountReceived").HasPrecision(18, 2).IsRequired();
        builder.Property(p => p.CreatedAt).HasColumnName("CreatedAt").IsRequired();

        builder.HasOne(p => p.Sale)
            .WithMany(s => s.Payments)
            .HasForeignKey(p => p.SaleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}