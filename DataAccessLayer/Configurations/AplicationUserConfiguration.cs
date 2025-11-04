using DataAccessLayer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Configurations
{
    public class AplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        void IEntityTypeConfiguration<ApplicationUser>.Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(u => u.FullName)
                .HasMaxLength(50);


            builder.HasMany(u=>u.Orders)
                .WithOne(u=>u.User)
                .HasForeignKey(u=>u.UserId)
                .OnDelete(DeleteBehavior.Cascade);
                
        }
    }
}
