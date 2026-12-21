
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models;

namespace Orvanta.Data.Configurations
{
    public class GoodsReceiptConfiguration : IEntityTypeConfiguration<GoodsReceipt>
    {
        public void Configure(EntityTypeBuilder<GoodsReceipt> builder)
        {
            // Table Name
            builder.ToTable("GoodsReceipts");

            // Primary Key
            builder.HasKey(gr => gr.Id);

            // Properties
            builder.Property(gr => gr.ReceiptNumber).IsRequired().HasMaxLength(30);
            builder.Property(gr => gr.ReceiptDate).IsRequired();
            builder.Property(gr => gr.Notes).HasMaxLength(1000);
            builder.Property(gr => gr.ReceivedByUserId).IsRequired();
            builder.Property(gr => gr.CreatedAt).IsRequired();
            builder.Property(gr => gr.Status).IsRequired();
            builder.Property(gr => gr.RejectionReason).HasMaxLength(1000);

            // Indexes
            builder.HasIndex(gr => gr.ReceiptNumber).IsUnique();
            builder.HasIndex(gr => gr.ReceiptDate);
            builder.HasIndex(gr => gr.PurchaseOrderId);
            builder.HasIndex(gr => gr.WarehouseId);
            builder.HasIndex(gr => gr.Status);


            builder.HasOne(gr => gr.ApprovedByUser)
                .WithMany()
                .HasForeignKey(gr => gr.ApprovedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Purchase Order Relationship
            builder.HasOne(gr => gr.PurchaseOrder).WithMany(po => po.GoodsReceipts)
                .HasForeignKey(gr => gr.PurchaseOrderId).OnDelete(DeleteBehavior.Restrict);

            // Warehouse Relationship
            builder.HasOne(gr => gr.Warehouse).WithMany(gr => gr.GoodsReceipts)
                .HasForeignKey(gr => gr.WarehouseId).OnDelete(DeleteBehavior.Restrict);

            // Received By User Relationship
            builder.HasOne(gr => gr.ReceivedByUser).WithMany(gr => gr.GoodsReceipts)
                .HasForeignKey(gr => gr.ReceivedByUserId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
