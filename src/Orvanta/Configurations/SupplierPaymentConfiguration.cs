
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class SupplierPaymentConfiguration : IEntityTypeConfiguration<SupplierPayment>
    {
        public void Configure(EntityTypeBuilder<SupplierPayment> builder)
        {
            // Table Name
            builder.ToTable("SupplierPayments");

            // Primary Key
            builder.HasKey(sp => sp.Id);

            // Properties
            builder.Property(sp => sp.PaymentNumber).IsRequired().HasMaxLength(30);
            builder.Property(sp => sp.PaymentDate).IsRequired();
            builder.Property(sp => sp.Amount).HasPrecision(18, 2);
            builder.Property(sp => sp.PaymentMethod).IsRequired().HasConversion<string>().HasMaxLength(30);
            builder.Property(sp => sp.ReferenceNumber).HasMaxLength(100);
            builder.Property(sp => sp.Notes).HasMaxLength(1000);
            builder.Property(sp => sp.CreatedByUserId).IsRequired();
            builder.Property(sp => sp.CreatedAt).IsRequired();


            // Indexes
            builder.HasIndex(sp => sp.PaymentNumber).IsUnique();
            builder.HasIndex(sp => sp.PaymentDate);
            builder.HasIndex(sp => sp.SupplierId);

            // Supplier Relationship
            builder.HasOne(sp => sp.Supplier).WithMany(s => s.SupplierPayments)
                .HasForeignKey(sp => sp.SupplierId).OnDelete(DeleteBehavior.Restrict);



            // Created By User Relationship
            builder.HasOne(sp => sp.CreatedByUser).WithMany()
                .HasForeignKey(sp => sp.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
