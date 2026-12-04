
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            // Table Name
            builder.ToTable("Products");

            // Primary Key
            builder.HasKey(p => p.Id);

            // Properties
            builder.Property(p => p.Name).IsRequired().HasMaxLength(150);
            builder.Property(p => p.SKU).IsRequired().HasMaxLength(50);
            builder.Property(p => p.Description).HasMaxLength(500);
            builder.Property(p => p.Unit).IsRequired().HasMaxLength(30);
            builder.Property(p => p.CostPrice).HasPrecision(18, 2);
            builder.Property(p => p.SellingPrice).HasPrecision(18, 2);
            builder.Property(p => p.MinimumStockLevel).HasPrecision(18, 3);
            builder.Property(p => p.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(p => p.CreatedAt).IsRequired();


            // Indexes
            builder.HasIndex(p => p.SKU).IsUnique();
            builder.HasIndex(p => p.Name);

            // Relationships
            builder.HasOne(p => p.Category).WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
