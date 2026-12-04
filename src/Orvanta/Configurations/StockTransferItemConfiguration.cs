
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class StockTransferItemConfiguration : IEntityTypeConfiguration<StockTransferItem>
    {
        public void Configure(EntityTypeBuilder<StockTransferItem> builder)
        {
            // Table Name
            builder.ToTable("StockTransferItems");

            // Primary Key
            builder.HasKey(sti => sti.Id);

            // Properties
            builder.Property(sti => sti.Quantity).IsRequired().HasPrecision(18, 3);

            // Indexes
            builder.HasIndex(x => new { x.StockTransferId, x.ProductId }).IsUnique();


            // Stock Transfer Relationship
            builder.HasOne(sti => sti.StockTransfer).WithMany(st => st.Items)
                .HasForeignKey(sti => sti.StockTransferId).OnDelete(DeleteBehavior.Cascade);

            // Product Relationship
            builder.HasOne(sti => sti.Product).WithMany(p => p.StockTransferItems)
                .HasForeignKey(sti => sti.ProductId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
