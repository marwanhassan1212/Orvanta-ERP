
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            // Table Name
            builder.ToTable("AuditLogs");

            // Primary Key
            builder.HasKey(al => al.Id);

            // Properties
            builder.Property(al => al.UserId).IsRequired();
            builder.Property(al => al.Action).IsRequired().HasMaxLength(100);
            builder.Property(al => al.EntityType).IsRequired().HasMaxLength(100);
            builder.Property(al => al.OldValues).HasColumnType("nvarchar(max)");
            builder.Property(al => al.NewValues).HasColumnType("nvarchar(max)");
            builder.Property(al => al.IpAddress).HasMaxLength(45);
            builder.Property(al => al.CreatedAt).IsRequired();


            // Indexes
            builder.HasIndex(al => al.UserId);
            builder.HasIndex(al => al.CreatedAt);
            builder.HasIndex(al => new { al.EntityType, al.EntityId });

            // User Relationship
            builder.HasOne(al => al.User).WithMany(u => u.AuditLogs)
                .HasForeignKey(al => al.UserId).OnDelete(DeleteBehavior.Restrict);


        }
    }
}
