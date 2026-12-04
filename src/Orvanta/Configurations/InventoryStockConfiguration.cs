
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class InventoryStockConfiguration : IEntityTypeConfiguration<InventoryStock>
    {
        public void Configure(EntityTypeBuilder<InventoryStock> builder)
        {
            // Table Name
            builder.ToTable("InventoryStocks");

            // Primary Key
            builder.HasKey(s => s.Id);

            // Properties
            builder.Property(s => s.QuantityOnHand).IsRequired().HasPrecision(18, 3);
            builder.Property(s => s.QuantityReserved).IsRequired().HasPrecision(18, 3);
            builder.Property(s => s.LastUpdatedAt).IsRequired();

            // Row Version
            builder.Property(s => s.RowVersion).IsRowVersion();


            // Indexes
            builder.HasIndex(s => new { s.WarehouseId, s.ProductId }).IsUnique();


            // Warehouse Relationship
            builder.HasOne(s => s.Warehouse).WithMany(w => w.InventoryStocks)
                .HasForeignKey(s => s.WarehouseId).OnDelete(DeleteBehavior.Restrict);

            // Product Relationship
            builder.HasOne(s => s.Product).WithMany(p => p.InventoryStocks)
                .HasForeignKey(s => s.ProductId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
