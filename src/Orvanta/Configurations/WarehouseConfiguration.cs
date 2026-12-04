
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
    {
        public void Configure(EntityTypeBuilder<Warehouse> builder)
        {
            // Table Name
            builder.ToTable("Warehouses");

            // Primary Key
            builder.HasKey(w => w.Id);

            // Properties
            builder.Property(w => w.Name).IsRequired().HasMaxLength(150);
            builder.Property(w => w.Code).IsRequired().HasMaxLength(30);
            builder.Property(w => w.Location).HasMaxLength(300);
            builder.Property(w => w.IsActive).IsRequired().HasDefaultValue(true);
            builder.Property(w => w.CreatedAt).IsRequired();

            // Indexes
            builder.HasIndex(w => w.Code).IsUnique();
            builder.HasIndex(w => w.Name);
        }
    }
}
