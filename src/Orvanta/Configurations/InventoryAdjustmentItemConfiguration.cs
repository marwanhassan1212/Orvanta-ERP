
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class InventoryAdjustmentItemConfiguration : IEntityTypeConfiguration<InventoryAdjustmentItem>
    {
        public void Configure(EntityTypeBuilder<InventoryAdjustmentItem> builder)
        {
            // Table Name
            builder.ToTable("InventoryAdjustmentItems");

            // Primary Key
            builder.HasKey(iai => iai.Id);

            // Properties
            builder.Property(iai => iai.SystemQuantity).IsRequired().HasPrecision(18, 3);
            builder.Property(iai => iai.ActualQuantity).IsRequired().HasPrecision(18, 3);
            builder.Property(iai => iai.Difference).IsRequired().HasPrecision(18, 3);
            builder.Property(iai => iai.Notes).HasMaxLength(1000);


            // Indexes
            builder.HasIndex(x => new { x.InventoryAdjustmentId, x.ProductId }).IsUnique();

            // Inventory Adjustment Relationship
            builder.HasOne(iai => iai.InventoryAdjustment).WithMany(ia => ia.Items)
                .HasForeignKey(iai => iai.InventoryAdjustmentId).OnDelete(DeleteBehavior.Cascade);

            // Product Relationship
            builder.HasOne(iai => iai.Product).WithMany(p => p.InventoryAdjustmentItems)
                .HasForeignKey(iai => iai.ProductId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
