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
    public class ShipmentOfferConfiguration : IEntityTypeConfiguration<ShipmentOffer>
    {
        public void Configure(EntityTypeBuilder<ShipmentOffer> builder)
        {

            builder.ToTable("ShipmentOffers");

            builder.HasKey(so => so.Id);

            builder.Property(so => so.OfferPrice)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(so => so.Status)
                   .IsRequired()
                   .HasMaxLength(50);

            // Shipment (1) -> (M) ShipmentOffers
            builder.HasOne(so => so.Shipment)
                   .WithMany(s => s.ShipmentOffers)
                   .HasForeignKey(so => so.ShipmentId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Trip (1) -> (M) ShipmentOffers
            builder.HasOne(so => so.Trip)
                   .WithMany(t => t.ShipmentOffers)
                   .HasForeignKey(so => so.TripId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Traveler(User) (1) -> (M) ShipmentOffers
            builder.HasOne(so => so.Traveler)
                   .WithMany(u => u.ShipmentOffers)
                   .HasForeignKey(so => so.TravelerId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
