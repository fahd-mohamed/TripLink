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
     
      public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
    {
        public void Configure(EntityTypeBuilder<Shipment> builder)
        {
            builder.ToTable("Shipments");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(s => s.Description)
                   .IsRequired()
                   .HasMaxLength(1000);

            builder.Property(s => s.Weight)
                   .HasColumnType("decimal(18,2)");

            builder.Property(s => s.Length)
                   .HasColumnType("decimal(18,2)");

            builder.Property(s => s.Width)
                   .HasColumnType("decimal(18,2)");

            builder.Property(s => s.Height)
                   .HasColumnType("decimal(18,2)");

            builder.Property(s => s.ExpectedPrice)
                   .HasColumnType("decimal(18,2)");

            builder.Property(s => s.Status)
                   .HasMaxLength(50);

            builder.HasOne(s => s.Sender)
                   .WithMany(u => u.Shipments)
                   .HasForeignKey(s => s.SenderId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(s => s.Category)
                   .WithMany(c => c.Shipments)
                   .HasForeignKey(s => s.CategoryId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(s => s.Payment)
                   .WithOne(p => p.Shipment)
                   .HasForeignKey<Payment>(p => p.ShipmentId);

            builder.HasOne(s => s.Conversation)
                   .WithOne(c => c.Shipment)
                   .HasForeignKey<Conversation>(c => c.ShipmentId);
        }
    }
}
