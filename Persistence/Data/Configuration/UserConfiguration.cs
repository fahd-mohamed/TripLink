using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data.Configuration
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasKey(N => N.NationalID);
            builder.Property(N => N.NationalID).ValueGeneratedNever();

            builder.Property(x => x.FirstName)
                .IsRequired()
                .HasMaxLength(50);
            builder.Property(x => x.LastName)
                  .IsRequired()
                  .HasMaxLength(50);
            builder.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(100);
            builder.HasIndex(x => x.Email)
               .IsUnique();
            builder.Property(x => x.Phone)
                .IsRequired();

            builder.Property(x => x.PasswordHash)
                  .IsRequired();

            builder.Property(x => x.Address)
                   .HasMaxLength(250);

            builder.Property(x => x.VerificationScore)
                   .HasDefaultValue(0);

            builder.Property(x => x.Bio)
                   .HasMaxLength(500);

            builder.Property(x => x.NationalIDImage)
                   .HasMaxLength(255);

            builder.Property(x => x.Verification)
                   .HasConversion<string>()
                   .IsRequired();

            builder.Property(x => x.Role)
                   .IsRequired()
                   .HasMaxLength(30);


        }
    }
}
