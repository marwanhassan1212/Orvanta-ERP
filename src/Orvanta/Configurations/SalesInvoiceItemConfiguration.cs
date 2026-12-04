
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class SalesInvoiceItemConfiguration : IEntityTypeConfiguration<SalesInvoiceItem>
    {
        public void Configure(EntityTypeBuilder<SalesInvoiceItem> builder)
        {
            // Table Name
            builder.ToTable("SalesInvoiceItems");

            // Primary Key
            builder.HasKey(sii => sii.Id);

            // Properties
            builder.Property(sii => sii.Quantity).HasPrecision(18, 3);
            builder.Property(sii => sii.UnitPrice).HasPrecision(18, 2);      
            builder.Property(sii => sii.Discount).HasPrecision(18, 2);
            builder.Property(sii => sii.TaxAmount).HasPrecision(18, 2);
            builder.Property(sii => sii.LineTotal).HasPrecision(18, 2);

            // Indexes
            builder.HasIndex(sii => sii.SalesInvoiceId);
            builder.HasIndex(sii => sii.SalesOrderItemId);
            builder.HasIndex(sii => sii.ProductId);

            // Sales Invoice Relationship
            builder.HasOne(sii => sii.SalesInvoice).WithMany(si => si.Items)
                .HasForeignKey(sii => sii.SalesInvoiceId).OnDelete(DeleteBehavior.Cascade);



            // Sales Order Item Relationship
            builder.HasOne(sii => sii.SalesOrderItem).WithMany(soi => soi.SalesInvoiceItems)
                .HasForeignKey(sii => sii.SalesOrderItemId).OnDelete(DeleteBehavior.Restrict);

            // Product Relationship
            builder.HasOne(sii => sii.Product).WithMany(p => p.SalesInvoiceItems)
                .HasForeignKey(sii => sii.ProductId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
