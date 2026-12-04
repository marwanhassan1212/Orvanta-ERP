
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class InventoryTransactionConfiguration : IEntityTypeConfiguration<InventoryTransaction>
    {
        public void Configure(EntityTypeBuilder<InventoryTransaction> builder)
        {
            // Table Name
            builder.ToTable("InventoryTransactions");

            // Primary Key
            builder.HasKey(t => t.Id);

            // Properties
            builder.Property(t => t.TransactionType).IsRequired().HasConversion<string>().HasMaxLength(30);
            builder.Property(t => t.Quantity).IsRequired().HasPrecision(18, 3);
            builder.Property(t => t.UnitCost).IsRequired().HasPrecision(18, 2);
            builder.Property(t => t.ReferenceType).HasMaxLength(50);
            builder.Property(t => t.Notes).HasMaxLength(1000);
            builder.Property(t => t.CreatedByUserId).IsRequired();
            builder.Property(t => t.CreatedAt).IsRequired();


            // Indexes
            builder.HasIndex(t => t.WarehouseId);
            builder.HasIndex(t => t.ProductId);
            builder.HasIndex(t => t.TransactionType);
            builder.HasIndex(t => t.CreatedAt);
            builder.HasIndex(t => new { t.ReferenceType, t.ReferenceId });

            // Warehouse Relationship
            builder.HasOne(t => t.Warehouse).WithMany(w => w.InventoryTransactions)
                .HasForeignKey(t => t.WarehouseId).OnDelete(DeleteBehavior.Restrict);

            // Product Relationship
            builder.HasOne(t => t.Product).WithMany(p => p.InventoryTransactions)
                .HasForeignKey(t => t.ProductId).OnDelete(DeleteBehavior.Restrict);

            // Created By User Relationship
            builder.HasOne(t => t.CreatedByUser).WithMany(u => u.InventoryTransactions)
                .HasForeignKey(t => t.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
