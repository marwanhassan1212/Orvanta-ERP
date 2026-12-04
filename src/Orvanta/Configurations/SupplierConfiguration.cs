
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            // Table Name
            builder.ToTable("Suppliers");

            // Primary Key
            builder.HasKey(s => s.Id);

            // Properties
            builder.Property(s => s.Name).IsRequired().HasMaxLength(150);
            builder.Property(s => s.Email).HasMaxLength(150);
            builder.Property(s => s.Phone).HasMaxLength(20);
            builder.Property(s => s.Address).HasMaxLength(300);
            builder.Property(s => s.TaxNumber).HasMaxLength(50);
            builder.Property(s => s.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(s => s.CreatedAt).IsRequired();


            // Indexes
            builder.HasIndex(s => s.Name);
            builder.HasIndex(s => s.TaxNumber).IsUnique().HasFilter("[TaxNumber] IS NOT NULL");


        }
    }
}
