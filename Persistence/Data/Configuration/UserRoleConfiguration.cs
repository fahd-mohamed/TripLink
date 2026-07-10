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
    public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
       
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            // Composite Primary Key
            builder.HasKey(x => new { x.UserId, x.RoleId });

            // Relationship with User
            builder.HasOne(x => x.User)
                   .WithMany(x => x.UserRoles)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relationship with Role
            builder.HasOne(x => x.Role)
                       .WithMany(x => x.UserRoles)
                       .HasForeignKey(x => x.RoleId)
                       .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
