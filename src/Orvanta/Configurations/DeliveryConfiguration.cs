
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class DeliveryConfiguration : IEntityTypeConfiguration<Delivery>
    {
        public void Configure(EntityTypeBuilder<Delivery> builder)
        {
            // Table Name
            builder.ToTable("Deliveries");

            // Primary Key
            builder.HasKey(d => d.Id);

            // Properties
            builder.Property(d => d.DeliveryNumber).IsRequired().HasMaxLength(30);
            builder.Property(d => d.DeliveryDate).IsRequired();
            builder.Property(d => d.Status).IsRequired().HasConversion<string>().HasMaxLength(30);
            builder.Property(d => d.Notes).HasMaxLength(1000);          
            builder.Property(d => d.DeliveredByUserId).IsRequired();
            builder.Property(d => d.CreatedAt).IsRequired();


            // Indexes
            builder.HasIndex(d => d.DeliveryNumber).IsUnique();
            builder.HasIndex(d => d.DeliveryDate);
            builder.HasIndex(d => d.Status);
            builder.HasIndex(d => d.SalesOrderId);
            builder.HasIndex(d => d.WarehouseId);
            builder.HasIndex(d => d.DriverId);

            // Sales Order Relationship
            builder.HasOne(d => d.SalesOrder).WithMany(so => so.Deliveries)
                .HasForeignKey(d => d.SalesOrderId).OnDelete(DeleteBehavior.Restrict);

            // Warehouse Relationship
            builder.HasOne(d => d.Warehouse).WithMany(w => w.Deliveries)
                .HasForeignKey(d => d.WarehouseId).OnDelete(DeleteBehavior.Restrict);

            // Driver Relationship
            builder.HasOne(d => d.Driver).WithMany(dr => dr.Deliveries)
                .HasForeignKey(d => d.DriverId).OnDelete(DeleteBehavior.Restrict);

            // Delivered By User Relationship
            builder.HasOne(d => d.DeliveredByUser).WithMany(u => u.Deliveries)
                .HasForeignKey(d => d.DeliveredByUserId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
