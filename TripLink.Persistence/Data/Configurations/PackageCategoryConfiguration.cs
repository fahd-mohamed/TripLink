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
    public class PackageCategoryConfiguration : IEntityTypeConfiguration<PackageCategory>
    {
        public void Configure(EntityTypeBuilder<PackageCategory> builder)
        {
            builder.ToTable("PackageCategories");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasMany(c => c.Shipments)
                   .WithOne(s => s.Category)
                   .HasForeignKey(s => s.CategoryId);
        }
    }
}
