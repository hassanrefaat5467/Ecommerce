using ECommerce.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Configurations
{
    public  class ProuductConfiguration :IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(p => p.Price)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(p => p.Description)
                   .HasMaxLength(500);

            builder.HasOne(p => p.Category)
                   .WithMany(c => c.Products)
                   .HasForeignKey(p => p.CategoryId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.Property(p => p.Photo)
                   .HasMaxLength(500);

            builder.HasMany(p => p.OrderProducts)
                      .WithOne(op => op.Product)
                      .HasForeignKey(op => op.ProductId);

            builder.HasMany(p => p.Carts)
                   .WithMany(c => c.Products)
                   .UsingEntity(j => j.ToTable("CartProducts"));
        }

    }
}
