using ECommerce.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations
{
    public class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.HasKey(c => c.Id);



            builder.HasMany(c => c.Products)
                   .WithMany(p => p.Carts)
                   .UsingEntity(j => j.ToTable("CartProducts"));
        }
    }
}
