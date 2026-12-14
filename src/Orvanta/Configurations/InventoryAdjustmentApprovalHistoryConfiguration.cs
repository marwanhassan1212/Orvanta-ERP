
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models;

namespace Orvanta.Data.Configurations
{
    public class InventoryAdjustmentApprovalHistoryConfiguration : IEntityTypeConfiguration<InventoryAdjustmentApprovalHistory>
    {
        public void Configure(
            EntityTypeBuilder<InventoryAdjustmentApprovalHistory> builder)
        {
            builder.ToTable("InventoryAdjustmentApprovalHistories");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Action).HasConversion<string>().HasMaxLength(30).IsRequired();
            builder.Property(x => x.PerformedByUserId).IsRequired();
            builder.Property(x => x.PerformedAt).IsRequired();
            builder.Property(x => x.Reason).HasMaxLength(500);


            builder.HasOne(x => x.InventoryAdjustment).WithMany(x => x.ApprovalHistories).HasForeignKey(x => x.InventoryAdjustmentId)
            .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.PerformedByUser).WithMany()
                .HasForeignKey(x => x.PerformedByUserId).OnDelete(DeleteBehavior.Restrict);


            builder.HasIndex(x => new
            {
                x.InventoryAdjustmentId,
                x.PerformedAt
            });
        }
    }
}
