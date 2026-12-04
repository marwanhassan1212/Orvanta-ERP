using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Configurations
{
    public class SalesOrderItemConfiguration : IEntityTypeConfiguration<SalesOrderItem>
    {
        public void Configure(EntityTypeBuilder<SalesOrderItem> builder)
        {
            // Table Name
            builder.ToTable("SalesOrderItems");

            // Primary Key
            builder.HasKey(soi => soi.Id);

            // Properties
            builder.Property(soi => soi.Quantity).HasPrecision(18, 3);
            builder.Property(soi => soi.UnitPrice).HasPrecision(18, 2);
            builder.Property(soi => soi.Discount).HasPrecision(18, 2);
            builder.Property(soi => soi.LineTotal).HasPrecision(18, 2);


            // Indexes
            builder.HasIndex(soi => soi.SalesOrderId);
            builder.HasIndex(soi => soi.ProductId);

            // Sales Order Relationship
            builder.HasOne(soi => soi.SalesOrder).WithMany(so => so.Items)
                .HasForeignKey(soi => soi.SalesOrderId).OnDelete(DeleteBehavior.Cascade);

            // Product Relationship
            builder.HasOne(soi => soi.Product).WithMany(p => p.SalesOrderItems)
                .HasForeignKey(soi => soi.ProductId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
