
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class PurchaseInvoiceConfiguration : IEntityTypeConfiguration<PurchaseInvoice>
    {
        public void Configure(EntityTypeBuilder<PurchaseInvoice> builder)
        {
            // Table Name
            builder.ToTable("PurchaseInvoices");

            // Primary Key
            builder.HasKey(pi => pi.Id);

            // Properties
            builder.Property(pi => pi.InvoiceNumber).IsRequired().HasMaxLength(30);
            builder.Property(pi => pi.SupplierInvoiceNumber).HasMaxLength(50);
            builder.Property(pi => pi.InvoiceDate).IsRequired();
            builder.Property(pi => pi.DueDate);
            builder.Property(pi => pi.SubTotal).IsRequired().HasPrecision(18, 2);
            builder.Property(pi => pi.Discount).IsRequired().HasPrecision(18, 2);
            builder.Property(pi => pi.TaxAmount).IsRequired().HasPrecision(18, 2);
            builder.Property(pi => pi.TotalAmount).IsRequired().HasPrecision(18, 2);
            builder.Property(pi => pi.Status).IsRequired().HasConversion<string>().HasMaxLength(30);
            builder.Property(pi => pi.CreatedByUserId).IsRequired();
            builder.Property(pi => pi.ApprovedByUserId);
            builder.Property(pi => pi.ApprovedAt);
            builder.Property(pi => pi.CreatedAt).IsRequired();


            // Indexes
            builder.HasIndex(pi => new
            {
                pi.SupplierId,
                pi.SupplierInvoiceNumber
            })
            .IsUnique()
            .HasFilter("[SupplierInvoiceNumber] IS NOT NULL");
            builder.HasIndex(pi => pi.InvoiceDate);
            builder.HasIndex(pi => pi.Status);
            builder.HasIndex(pi => pi.SupplierId);

            // Supplier Relationship
            builder.HasOne(pi => pi.Supplier).WithMany(s => s.PurchaseInvoices)
                .HasForeignKey(pi => pi.SupplierId).OnDelete(DeleteBehavior.Restrict);



            // Created By User Relationship
            builder.HasOne(pi => pi.CreatedByUser).WithMany(u => u.CreatedPurchaseInvoices)
                .HasForeignKey(pi => pi.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
                


            // Approved By User Relationship
            builder.HasOne(pi => pi.ApprovedByUser).WithMany(u => u.ApprovedPurchaseInvoices)
                .HasForeignKey(pi => pi.ApprovedByUserId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
