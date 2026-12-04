
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class InventoryAdjustmentConfiguration : IEntityTypeConfiguration<InventoryAdjustment>
    {
        public void Configure(EntityTypeBuilder<InventoryAdjustment> builder)
        {
            // Table Name
            builder.ToTable("InventoryAdjustments");

            // Primary Key
            builder.HasKey(ia => ia.Id);

            // Properties
            builder.Property(ia => ia.AdjustmentNumber).IsRequired().HasMaxLength(30);
            builder.Property(ia => ia.AdjustmentDate).IsRequired();
            builder.Property(ia => ia.Status).IsRequired().HasConversion<string>().HasMaxLength(30);
            builder.Property(ia => ia.Reason).IsRequired().HasMaxLength(500);
            builder.Property(ia => ia.CreatedByUserId).IsRequired();
            builder.Property(ia => ia.CreatedAt).IsRequired();


            // Indexes
            builder.HasIndex(ia => ia.AdjustmentNumber).IsUnique();
            builder.HasIndex(ia => ia.AdjustmentDate);
            builder.HasIndex(ia => ia.Status);
            builder.HasIndex(ia => ia.WarehouseId);

            // Warehouse Relationship
            builder.HasOne(ia => ia.Warehouse).WithMany(w => w.InventoryAdjustments)
                .HasForeignKey(ia => ia.WarehouseId).OnDelete(DeleteBehavior.Restrict);



            // Created By User Relationship
            builder.HasOne(ia => ia.CreatedByUser).WithMany(u => u.InventoryAdjustments)
                .HasForeignKey(ia => ia.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);


            // Approved By User Relationship
            builder.HasOne(ia => ia.ApprovedByUser).WithMany(u => u.ApprovedInventoryAdjustments)
                .HasForeignKey(ia => ia.ApprovedByUserId).OnDelete(DeleteBehavior.Restrict);




        }
    }
}
