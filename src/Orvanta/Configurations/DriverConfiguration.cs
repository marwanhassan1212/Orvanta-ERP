
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class DriverConfiguration : IEntityTypeConfiguration<Driver>
    {
        public void Configure(EntityTypeBuilder<Driver> builder)
        {
            // Table Name
            builder.ToTable("Drivers");

            // Primary Key
            builder.HasKey(d => d.Id);

            // Properties
            builder.Property(d => d.UserId).IsRequired();            
            builder.Property(d => d.LicenseNumber).IsRequired().HasMaxLength(50);

            // Indexes
            builder.HasIndex(d => d.UserId).IsUnique();
            builder.HasIndex(d => d.LicenseNumber).IsUnique();

            // User Relationship
            builder.HasOne(d => d.User).WithOne()
                .HasForeignKey<Driver>(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
