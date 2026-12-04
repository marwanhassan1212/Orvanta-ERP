
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class InvoiceApprovalHistoryConfiguration : IEntityTypeConfiguration<InvoiceApprovalHistory>
    {
        public void Configure(EntityTypeBuilder<InvoiceApprovalHistory> builder)
        {
            // Table Name
            builder.ToTable("InvoiceApprovalHistories");

            // Primary Key
            builder.HasKey(iah => iah.Id);

            // Properties
            builder.Property(iah => iah.DocumentType).IsRequired().HasConversion<string>().HasMaxLength(30);
            builder.Property(iah => iah.Action).IsRequired().HasConversion<string>().HasMaxLength(30);
            builder.Property(iah => iah.PerformedByUserId).IsRequired();
            builder.Property(iah => iah.Reason).HasMaxLength(1000);
            builder.Property(iah => iah.PerformedAt).IsRequired();


            // Indexes
            builder.HasIndex(iah => new
            {
                iah.DocumentType,
                iah.DocumentId
            });
            builder.HasIndex(iah => iah.PerformedByUserId);
            builder.HasIndex(iah => iah.PerformedAt);

            // Performed By User Relationship
            builder.HasOne(iah => iah.PerformedByUser).WithMany(u => u.InvoiceApprovalHistories)
                .HasForeignKey(iah => iah.PerformedByUserId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
