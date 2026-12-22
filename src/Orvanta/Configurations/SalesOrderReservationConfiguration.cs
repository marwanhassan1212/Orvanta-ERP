
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models;

namespace Orvanta.Data.Configurations
{
    public class SalesOrderReservationConfiguration
        : IEntityTypeConfiguration<SalesOrderReservation>
    {
        public void Configure(EntityTypeBuilder<SalesOrderReservation> builder)
        {
            builder.ToTable("SalesOrderReservations");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.QuantityReserved)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(r => r.QuantityReleased)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(r => r.QuantityDispatched)
                .HasPrecision(18, 2)
                .IsRequired();

            builder.Property(r => r.CreatedAt)
                .IsRequired();

            // Sales Order Relationship
            builder.HasOne(r => r.SalesOrder)
                .WithMany()
                .HasForeignKey(r => r.SalesOrderId)
                .OnDelete(DeleteBehavior.Restrict);

            // Sales Order Item Relationship
            builder.HasOne(r => r.SalesOrderItem)
                .WithMany()
                .HasForeignKey(r => r.SalesOrderItemId)
                .OnDelete(DeleteBehavior.Restrict);

            // Inventory Stock Relationship
            builder.HasOne(r => r.InventoryStock)
                .WithMany()
                .HasForeignKey(r => r.InventoryStockId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(r => r.SalesOrderId);
            builder.HasIndex(r => r.SalesOrderItemId);
            builder.HasIndex(r => r.InventoryStockId);
        }
    }
}
