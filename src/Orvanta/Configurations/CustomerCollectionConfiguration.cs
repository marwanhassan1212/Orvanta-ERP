
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class CustomerCollectionConfiguration : IEntityTypeConfiguration<CustomerCollection>
    {
        public void Configure(EntityTypeBuilder<CustomerCollection> builder)
        {
            // Table Name
            builder.ToTable("CustomerCollections");

            // Primary Key
            builder.HasKey(cc => cc.Id);

            // Properties
            builder.Property(cc => cc.CollectionNumber).IsRequired().HasMaxLength(30);
            builder.Property(cc => cc.CollectionDate).IsRequired();
            builder.Property(cc => cc.Amount).HasPrecision(18, 2);
            builder.Property(cc => cc.PaymentMethod).IsRequired().HasConversion<string>().HasMaxLength(30);
            builder.Property(cc => cc.ReferenceNumber).HasMaxLength(100);
            builder.Property(cc => cc.Notes).HasMaxLength(1000);
            builder.Property(cc => cc.CreatedByUserId).IsRequired();
            builder.Property(cc => cc.CreatedAt).IsRequired();


            // Indexes
            builder.HasIndex(cc => cc.CollectionNumber).IsUnique();
            builder.HasIndex(cc => cc.CollectionDate);
            builder.HasIndex(cc => cc.CustomerId);

            // Customer Relationship
            builder.HasOne(cc => cc.Customer).WithMany(c => c.CustomerCollections)
                .HasForeignKey(cc => cc.CustomerId).OnDelete(DeleteBehavior.Restrict);

            // Created By User Relationship
            builder.HasOne(cc => cc.CreatedByUser).WithMany(u => u.CustomerCollections)
                .HasForeignKey(cc => cc.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
