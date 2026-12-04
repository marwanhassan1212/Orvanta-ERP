
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class SalesOrderConfiguration : IEntityTypeConfiguration<SalesOrder>
    {
        public void Configure(EntityTypeBuilder<SalesOrder> builder)
        {
            // Table Name
            builder.ToTable("SalesOrders");

            // Primary Key
            builder.HasKey(so => so.Id);

            // Properties
            builder.Property(so => so.OrderNumber).IsRequired().HasMaxLength(30);
            builder.Property(so => so.OrderDate).IsRequired();
            builder.Property(so => so.Status).IsRequired().HasConversion<string>().HasMaxLength(30);
            builder.Property(so => so.SubTotal).HasPrecision(18, 2);
            builder.Property(so => so.Discount).HasPrecision(18, 2);
            builder.Property(so => so.TaxAmount).HasPrecision(18, 2);
            builder.Property(so => so.TotalAmount).HasPrecision(18, 2);
            builder.Property(so => so.Notes).HasMaxLength(1000);          
            builder.Property(so => so.CreatedByUserId).IsRequired();
            builder.Property(so => so.CreatedAt).IsRequired();


            // Indexes
            builder.HasIndex(so => so.OrderNumber).IsUnique();
            builder.HasIndex(so => so.OrderDate);
            builder.HasIndex(so => so.Status);
            builder.HasIndex(so => so.CustomerId);

            // Customer Relationship
            builder.HasOne(so => so.Customer).WithMany(c => c.SalesOrders)
                .HasForeignKey(so => so.CustomerId).OnDelete(DeleteBehavior.Restrict);

            // Created By User Relationship
            builder.HasOne(so => so.CreatedByUser).WithMany(u => u.CreatedSalesOrders)
                .HasForeignKey(so => so.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);

            // Approved By User Relationship
            builder.HasOne(so => so.ApprovedByUser).WithMany(u => u.ApprovedSalesOrders)
                .HasForeignKey(so => so.ApprovedByUserId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
