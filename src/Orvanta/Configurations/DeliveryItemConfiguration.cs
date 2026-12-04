
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class DeliveryItemConfiguration : IEntityTypeConfiguration<DeliveryItem>
    {
        public void Configure(EntityTypeBuilder<DeliveryItem> builder)
        {
            // Table Name
            builder.ToTable("DeliveryItems");

            // Primary Key
            builder.HasKey(di => di.Id);

            // Properties
            builder.Property(di => di.Quantity).HasPrecision(18, 3);

            // Indexes
            builder.HasIndex(x => new { x.DeliveryId, x.ProductId }).IsUnique();
            builder.HasIndex(di => di.SalesOrderItemId);


            // Delivery Relationship
            builder.HasOne(di => di.Delivery).WithMany(d => d.Items)
                .HasForeignKey(di => di.DeliveryId).OnDelete(DeleteBehavior.Cascade);

            // Sales Order Item Relationship
            builder.HasOne(di => di.SalesOrderItem).WithMany(soi => soi.DeliveryItems)
                .HasForeignKey(di => di.SalesOrderItemId).OnDelete(DeleteBehavior.Restrict);

            // Product Relationship
            builder.HasOne(di => di.Product).WithMany(p => p.DeliveryItems)
                .HasForeignKey(di => di.ProductId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
