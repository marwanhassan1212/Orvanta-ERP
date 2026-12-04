
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class StockTransferConfiguration : IEntityTypeConfiguration<StockTransfer>
    {
        public void Configure(EntityTypeBuilder<StockTransfer> builder)
        {
            // Table Name
            builder.ToTable("StockTransfers");

            // Primary Key
            builder.HasKey(st => st.Id);

            // Properties
            builder.Property(st => st.TransferNumber).IsRequired().HasMaxLength(30);
            builder.Property(st => st.TransferDate).IsRequired();
            builder.Property(st => st.Status).IsRequired().HasConversion<string>().HasMaxLength(30);
            builder.Property(st => st.Notes).HasMaxLength(1000);
            builder.Property(st => st.CreatedByUserId).IsRequired();
            builder.Property(st => st.CreatedAt).IsRequired();


            // Indexes
            builder.HasIndex(st => st.TransferNumber).IsUnique();     
            builder.HasIndex(st => st.TransferDate);
            builder.HasIndex(st => st.Status);
            builder.HasIndex(st => st.SourceWarehouseId);
            builder.HasIndex(st => st.DestinationWarehouseId);

            // Source Warehouse Relationship
            builder.HasOne(st => st.SourceWarehouse).WithMany(w => w.SourceTransfers)
                .HasForeignKey(st => st.SourceWarehouseId).OnDelete(DeleteBehavior.Restrict);



            // Destination Warehouse Relationship
            builder.HasOne(st => st.DestinationWarehouse).WithMany(w => w.DestinationTransfers)
                .HasForeignKey(st => st.DestinationWarehouseId).OnDelete(DeleteBehavior.Restrict);



            // Created By User Relationship
            builder.HasOne(st => st.CreatedByUser).WithMany(u => u.CreatedStockTransfers).HasForeignKey(st => st.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Approved By User Relationship
            builder.HasOne(st => st.ApprovedByUser).WithMany(u => u.ApprovedStockTransfers)
                .HasForeignKey(st => st.ApprovedByUserId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
