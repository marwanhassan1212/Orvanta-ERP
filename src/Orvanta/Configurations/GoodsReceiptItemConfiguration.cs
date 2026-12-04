
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class GoodsReceiptItemConfiguration : IEntityTypeConfiguration<GoodsReceiptItem>
    {
        public void Configure(EntityTypeBuilder<GoodsReceiptItem> builder)
        {
            // Table Name
            builder.ToTable("GoodsReceiptItems");

            // Primary Key
            builder.HasKey(gri => gri.Id);

            // Properties
            builder.Property(gri => gri.ReceivedQuantity).IsRequired().HasPrecision(18, 3);
            builder.Property(gri => gri.Notes).HasMaxLength(1000);


            // Indexes
            builder.HasIndex(gri => gri.GoodsReceiptId);
            builder.HasIndex(gri => gri.PurchaseOrderItemId);
            builder.HasIndex(gri => gri.ProductId);

            // Goods Receipt Relationship
            builder.HasOne(gri => gri.GoodsReceipt).WithMany(gr => gr.Items)
                .HasForeignKey(gri => gri.GoodsReceiptId).OnDelete(DeleteBehavior.Cascade);

            // Purchase Order Item Relationship
            builder.HasOne(gri => gri.PurchaseOrderItem).WithMany(gri => gri.GoodsReceiptItems)
                .HasForeignKey(gri => gri.PurchaseOrderItemId).OnDelete(DeleteBehavior.Restrict);

            // Product Relationship
            builder.HasOne(gri => gri.Product).WithMany(p => p.GoodsReceiptItems)
                .HasForeignKey(gri => gri.ProductId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
