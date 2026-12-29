using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Infrastructure.Persistence.Configurations;

public class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.ToTable("Sales");
        builder.HasKey(s => s.IdSale);
        
        builder.Property(s => s.IdSale).HasColumnName("IdSale");
        builder.Property(s => s.TicketNumber).HasColumnName("TicketNumber").IsRequired().HasMaxLength(20);
        builder.Property(s => s.UserId).HasColumnName("UserId").IsRequired();
        builder.Property(s => s.CustomerId).HasColumnName("CustomerId");
        
        builder.Property(s => s.Subtotal).HasColumnName("Subtotal").HasPrecision(18, 2).IsRequired();
        builder.Property(s => s.DiscountPercentage).HasColumnName("DiscountPercentage").HasPrecision(5, 2).IsRequired();
        builder.Property(s => s.SurchargePercentage).HasColumnName("SurchargePercentage").HasPrecision(5, 2).IsRequired();
        builder.Property(s => s.DiscountAmount).HasColumnName("DiscountAmount").HasPrecision(18, 2).IsRequired();
        builder.Property(s => s.SurchargeAmount).HasColumnName("SurchargeAmount").HasPrecision(18, 2).IsRequired();
        builder.Property(s => s.Total).HasColumnName("Total").HasPrecision(18, 2).IsRequired();
        builder.Property(s => s.ChangeDue).HasColumnName("ChangeDue").HasPrecision(18, 2).IsRequired();
        
        builder.Property(s => s.Status).HasColumnName("Status").IsRequired();
        builder.Property(s => s.CreatedAt).HasColumnName("CreatedAt").IsRequired();
        
        builder.Property(s => s.VoidReason).HasColumnName("VoidReason").HasMaxLength(300);
        builder.Property(s => s.VoidedAt).HasColumnName("VoidedAt");
        builder.Property(s => s.VoidedByUserId).HasColumnName("VoidedByUserId");
        
        builder.HasIndex(s => s.TicketNumber).IsUnique();
        builder.HasIndex(s => s.Status);
        builder.HasIndex(s => s.CreatedAt);
        
        builder.HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}