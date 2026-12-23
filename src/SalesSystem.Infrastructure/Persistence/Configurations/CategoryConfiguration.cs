using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Infrastructure.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("category");
        builder.HasKey(c => c.IdCategory);

        builder.Property(c => c.IdCategory)
            .HasColumnName("IdCategory");

        builder.Property(c => c.Description)
            .HasColumnName("Description")
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.IsActive)
            .HasColumnName("IsActive")
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(c => c.CreatedAt)
            .HasColumnName("CreatedAt")
            .IsRequired();

        builder.HasIndex(c => c.Description).IsUnique();
    }
}