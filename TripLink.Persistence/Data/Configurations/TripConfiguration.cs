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
    public class TripConfiguration : IEntityTypeConfiguration<Trip>
    {
        public void Configure(EntityTypeBuilder<Trip> builder)
        {
            builder.ToTable("Trips");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.FromCountry)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(t => t.FromCity)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(t => t.ToCountry)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(t => t.ToCity)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(t => t.TransportationType)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.Property(t => t.AvailableWeight)
                   .HasColumnType("decimal(18,2)");

            builder.Property(t => t.RemainingWeight)
                   .HasColumnType("decimal(18,2)");

            builder.Property(t => t.Description)
                   .HasMaxLength(500);

            builder.Property(t => t.Status)
                   .IsRequired()
                   .HasMaxLength(50);

            builder.HasOne(t => t.Traveler)
                   .WithMany(u => u.Trips)
                   .HasForeignKey(t => t.TravelerId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
