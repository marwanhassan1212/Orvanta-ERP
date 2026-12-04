
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class PurchaseOrderItemConfiguration : IEntityTypeConfiguration<PurchaseOrderItem>
    {
        public void Configure(EntityTypeBuilder<PurchaseOrderItem> builder)
        {
            // Table Name
            builder.ToTable("PurchaseOrderItems");

            // Primary Key
            builder.HasKey(poi => poi.Id);

            // Properties
            builder.Property(poi => poi.Quantity).IsRequired().HasPrecision(18, 3);
            builder.Property(poi => poi.UnitPrice).IsRequired().HasPrecision(18, 2);
            builder.Property(poi => poi.Discount).IsRequired().HasPrecision(18, 2);
            builder.Property(poi => poi.LineTotal).IsRequired().HasPrecision(18, 2);

            // Indexes
            builder.HasIndex(poi => poi.PurchaseOrderId);
            builder.HasIndex(poi => poi.ProductId);

            // Purchase Order Relationship
            builder.HasOne(poi => poi.PurchaseOrder).WithMany(po => po.Items)
                .HasForeignKey(poi => poi.PurchaseOrderId)
                .OnDelete(DeleteBehavior.Cascade);


            // Product Relationship
            builder.HasOne(poi => poi.Product).WithMany(p => p.PurchaseOrderItems)
                .HasForeignKey(poi => poi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
