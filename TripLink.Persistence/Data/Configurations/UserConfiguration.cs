using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TripLink.Domain.Entities;

namespace TripLink.Persistence.Data.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.FirstName)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(u => u.LastName)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(u => u.Email)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasIndex(u => u.Email)
                   .IsUnique();

            builder.Property(u => u.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.HasIndex(u => u.PhoneNumber)
                   .IsUnique();

            builder.Property(u => u.PasswordHash)
                   .IsRequired();

            builder.Property(u => u.ProfileImage)
                   .HasMaxLength(500);

            builder.Property(u => u.NationalId)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.HasIndex(u => u.NationalId)
                   .IsUnique();

            builder.Property(u => u.Rating)
                   .HasPrecision(3, 2)
                   .HasDefaultValue(0);

            builder.Property(u => u.IsVerified)
                   .HasDefaultValue(false);

            // Wallet (1:1)
            builder.HasOne(u => u.Wallet)
                   .WithOne(w => w.User)
                   .HasForeignKey<Wallet>(w => w.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Trips (1:M)
            builder.HasMany(u => u.Trips)
                   .WithOne(t => t.Traveler)
                   .HasForeignKey(t => t.TravelerId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Shipments (1:M)
            builder.HasMany(u => u.Shipments)
                   .WithOne(s => s.Sender)
                   .HasForeignKey(s => s.SenderId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Shipment Offers (1:M)
            builder.HasMany(u => u.ShipmentOffers)
                   .WithOne(o => o.Traveler)
                   .HasForeignKey(o => o.TravelerId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Notifications (1:M)
            builder.HasMany(u => u.Notifications)
                   .WithOne(n => n.User)
                   .HasForeignKey(n => n.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Messages (1:M)
            builder.HasMany(u => u.Messages)
                   .WithOne(m => m.Sender)
                   .HasForeignKey(m => m.SenderId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Reviews Given
            builder.HasMany(u => u.ReviewsGiven)
                   .WithOne(r => r.Reviewer)
                   .HasForeignKey(r => r.ReviewerId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Reviews Received
            builder.HasMany(u => u.ReviewsReceived)
                   .WithOne(r => r.ReviewedUser)
                   .HasForeignKey(r => r.ReviewedUserId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Reports Created
            builder.HasMany(u => u.ReportsCreated)
                   .WithOne(r => r.Reporter)
                   .HasForeignKey(r => r.ReporterId)
                   .OnDelete(DeleteBehavior.Restrict);

            // Reports Received
            builder.HasMany(u => u.ReportsReceived)
                   .WithOne(r => r.ReportedUser)
                   .HasForeignKey(r => r.ReportedUserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
