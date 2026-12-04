using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Configurations
{
    public class PurchaseOrderConfiguration : IEntityTypeConfiguration<PurchaseOrder>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrder> builder)
        {
            // Table Name
            builder.ToTable("PurchaseOrders");

            // Primary Key
            builder.HasKey(po => po.Id);

            // Properties
            builder.Property(po => po.OrderNumber).IsRequired().HasMaxLength(30);
            builder.Property(po => po.OrderDate).IsRequired();
            builder.Property(po => po.ExpectedDeliveryDate);
            builder.Property(po => po.Status).IsRequired().HasConversion<string>().HasMaxLength(30);
            builder.Property(po => po.Notes).HasMaxLength(1000);
            builder.Property(po => po.CreatedByUserId).IsRequired();
            builder.Property(po => po.CreatedAt).IsRequired();


            // Indexes
            builder.HasIndex(po => po.OrderNumber).IsUnique();
            builder.HasIndex(po => po.OrderDate);
            builder.HasIndex(po => po.Status);

            // Supplier Relationship
            builder.HasOne(po => po.Supplier).WithMany(s => s.PurchaseOrders).HasForeignKey(po => po.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            // Created By User Relationship
            builder.HasOne(po => po.CreatedByUser).WithMany(pr => pr.PurchaseOrders)
                .HasForeignKey(po => po.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
