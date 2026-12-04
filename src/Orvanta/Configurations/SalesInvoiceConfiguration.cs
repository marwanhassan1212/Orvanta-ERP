
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class SalesInvoiceConfiguration : IEntityTypeConfiguration<SalesInvoice>
    {
        public void Configure(EntityTypeBuilder<SalesInvoice> builder)
        {
            // Table Name
            builder.ToTable("SalesInvoices");

            // Primary Key
            builder.HasKey(si => si.Id);

            // Properties
            builder.Property(si => si.InvoiceNumber).IsRequired().HasMaxLength(30);
            builder.Property(si => si.InvoiceDate).IsRequired();
            builder.Property(si => si.SubTotal).HasPrecision(18, 2);
            builder.Property(si => si.Discount).HasPrecision(18, 2);
            builder.Property(si => si.TaxAmount).HasPrecision(18, 2);
            builder.Property(si => si.TotalAmount).HasPrecision(18, 2);
            builder.Property(si => si.Status).IsRequired().HasConversion<string>().HasMaxLength(30);
            builder.Property(si => si.CreatedByUserId).IsRequired();
            builder.Property(si => si.CreatedAt).IsRequired();

            // Indexes
            builder.HasIndex(si => si.InvoiceNumber).IsUnique();
            builder.HasIndex(si => si.InvoiceDate);
            builder.HasIndex(si => si.Status);
            builder.HasIndex(si => si.CustomerId);
            builder.HasIndex(si => si.SalesOrderId);

            // Customer Relationship
            builder.HasOne(si => si.Customer).WithMany(c => c.SalesInvoices)
                .HasForeignKey(si => si.CustomerId).OnDelete(DeleteBehavior.Restrict);

            // Sales Order Relationship
            builder.HasOne(si => si.SalesOrder).WithOne(so => so.SalesInvoice)
                .HasForeignKey<SalesInvoice>(si => si.SalesOrderId).OnDelete(DeleteBehavior.Restrict);

            // Created By User Relationship
            builder.HasOne(si => si.CreatedByUser).WithMany(u => u.CreatedSalesInvoices)
                .HasForeignKey(si => si.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
                
            // Approved By User Relationship
            builder.HasOne(si => si.ApprovedByUser).WithMany(u => u.ApprovedSalesInvoices)
                .HasForeignKey(si => si.ApprovedByUserId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
