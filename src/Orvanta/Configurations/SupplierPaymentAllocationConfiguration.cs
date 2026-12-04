
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class SupplierPaymentAllocationConfiguration : IEntityTypeConfiguration<SupplierPaymentAllocation>
    {
        public void Configure(EntityTypeBuilder<SupplierPaymentAllocation> builder)
        {
            // Table Name
            builder.ToTable("SupplierPaymentAllocations");

            // Primary Key
            builder.HasKey(spa => spa.Id);

            // Properties
            builder.Property(spa => spa.AllocatedAmount).HasPrecision(18, 2);


            builder.Property(spa => spa.AllocationDate).IsRequired();


            // Indexes
            builder.HasIndex(spa => new
            {
                spa.SupplierPaymentId,
                spa.PurchaseInvoiceId
            }).IsUnique();
            builder.HasIndex(spa => spa.PurchaseInvoiceId);

            // Supplier Payment Relationship
            builder.HasOne(spa => spa.SupplierPayment).WithMany(sp => sp.PaymentAllocations)
                .HasForeignKey(spa => spa.SupplierPaymentId).OnDelete(DeleteBehavior.Cascade);

            // Purchase Invoice Relationship
            builder.HasOne(spa => spa.PurchaseInvoice).WithMany(pi => pi.PaymentAllocations)
                .HasForeignKey(spa => spa.PurchaseInvoiceId).OnDelete(DeleteBehavior.Restrict);
                
                
        }
    }
}
