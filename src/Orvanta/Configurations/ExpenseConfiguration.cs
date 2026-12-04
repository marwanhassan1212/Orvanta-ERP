
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
    {
        public void Configure(EntityTypeBuilder<Expense> builder)
        {
            // Table Name
            builder.ToTable("Expenses");

            // Primary Key
            builder.HasKey(e => e.Id);

            // Properties
            builder.Property(e => e.ExpenseCategory).IsRequired().HasMaxLength(100);
            builder.Property(e => e.Description).IsRequired().HasMaxLength(300);
            builder.Property(e => e.Amount).HasPrecision(18, 2);
            builder.Property(e => e.ExpenseDate).IsRequired();
            builder.Property(e => e.ReferenceNumber).HasMaxLength(100);
            builder.Property(e => e.Notes).HasMaxLength(1000);
            builder.Property(e => e.CreatedByUserId).IsRequired();
            builder.Property(e => e.CreatedAt).IsRequired();
            builder.Property(e => e.Status).IsRequired().HasConversion<string>().HasMaxLength(30);
            builder.Property(e => e.ApprovedByUserId);
            builder.Property(e => e.ApprovedAt);
          

            // Indexes
            builder.HasIndex(e => e.ExpenseDate);
            builder.HasIndex(e => e.ExpenseCategory);
            builder.HasIndex(e => e.CreatedByUserId);
            builder.HasIndex(e => e.Status);

            // Created By User Relationship
            builder.HasOne(e => e.CreatedByUser).WithMany(u => u.Expenses)
                .HasForeignKey(e => e.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.ApprovedByUser).WithMany(u => u.ExpenseApprovals)
                .HasForeignKey(e => e.ApprovedByUserId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
