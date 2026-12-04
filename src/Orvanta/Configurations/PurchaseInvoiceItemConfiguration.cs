
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class PurchaseInvoiceItemConfiguration : IEntityTypeConfiguration<PurchaseInvoiceItem>
    {
        public void Configure(EntityTypeBuilder<PurchaseInvoiceItem> builder)
        {
            // Table Name
            builder.ToTable("PurchaseInvoiceItems");

            // Primary Key
            builder.HasKey(pii => pii.Id);

            // Properties
            builder.Property(pii => pii.Quantity).IsRequired().HasPrecision(18, 3);
            builder.Property(pii => pii.UnitPrice).IsRequired().HasPrecision(18, 2);
            builder.Property(pii => pii.Discount).IsRequired().HasPrecision(18, 2);
            builder.Property(pii => pii.TaxAmount).IsRequired().HasPrecision(18, 2);
            builder.Property(pii => pii.LineTotal).IsRequired().HasPrecision(18, 2);



            // Indexes
            builder.HasIndex(pii => pii.PurchaseInvoiceId);
            builder.HasIndex(pii => pii.GoodsReceiptItemId);
            builder.HasIndex(pii => pii.ProductId);

            // Purchase Invoice Relationship
            builder.HasOne(pii => pii.PurchaseInvoice).WithMany(pi => pi.Items)
                .HasForeignKey(pii => pii.PurchaseInvoiceId).OnDelete(DeleteBehavior.Cascade);



            // Goods Receipt Item Relationship
            builder.HasOne(pii => pii.GoodsReceiptItem)
                .WithMany(gri => gri.PurchaseInvoiceItems).HasForeignKey(pii => pii.GoodsReceiptItemId)
                .OnDelete(DeleteBehavior.Restrict);


            // Product Relationship
            builder.HasOne(pii => pii.Product).WithMany(p => p.PurchaseInvoiceItems)
                .HasForeignKey(pii => pii.ProductId).OnDelete(DeleteBehavior.Restrict);

        }

    }
}
