
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class CustomerPaymentAllocationConfiguration : IEntityTypeConfiguration<CustomerPaymentAllocation>
    {
        public void Configure(EntityTypeBuilder<CustomerPaymentAllocation> builder)
        {
            // Table Name
            builder.ToTable("CustomerPaymentAllocations");

            // Primary Key
            builder.HasKey(cpa => cpa.Id);

            // Properties
            builder.Property(cpa => cpa.AllocatedAmount).HasPrecision(18, 2);
            builder.Property(cpa => cpa.AllocationDate).IsRequired();


            // Indexes
            builder.HasIndex(cpa => new
            {
                cpa.CustomerCollectionId,
                cpa.SalesInvoiceId
            }).IsUnique();
            builder.HasIndex(cpa => cpa.SalesInvoiceId);

            // Customer Collection Relationship
            builder.HasOne(cpa => cpa.CustomerCollection).WithMany(cc => cc.PaymentAllocations)
                .HasForeignKey(cpa => cpa.CustomerCollectionId).OnDelete(DeleteBehavior.Cascade);

            // Sales Invoice Relationship
            builder.HasOne(cpa => cpa.SalesInvoice).WithMany(si => si.PaymentAllocations)
                .HasForeignKey(cpa => cpa.SalesInvoiceId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
