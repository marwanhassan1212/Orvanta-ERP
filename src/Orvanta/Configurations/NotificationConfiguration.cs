
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Orvanta.Models.Entities;

namespace Orvanta.Data.Configurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            // Table Name
            builder.ToTable("Notifications");

            // Primary Key
            builder.HasKey(n => n.Id);

            // Properties
            builder.Property(n => n.RecipientUserId).IsRequired();
            builder.Property(n => n.Title).IsRequired().HasMaxLength(200);
            builder.Property(n => n.Message).IsRequired().HasMaxLength(2000);
            builder.Property(n => n.Type).IsRequired().HasConversion<string>().HasMaxLength(30);
            builder.Property(n => n.ReferenceType).HasMaxLength(50);
            builder.Property(n => n.IsRead).IsRequired().HasDefaultValue(false);
            builder.Property(n => n.CreatedAt).IsRequired();


            // Indexes
            builder.HasIndex(n => n.RecipientUserId);
            builder.HasIndex(n => n.CreatedAt);
            builder.HasIndex(n => new { n.RecipientUserId, n.IsRead });

            // Recipient User Relationship
            builder.HasOne(n => n.RecipientUser).WithMany(u => u.SentNotifications)
                .HasForeignKey(n => n.RecipientUserId).OnDelete(DeleteBehavior.Restrict);

        }
    }
}
