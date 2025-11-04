using ECommerce.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Configurations
{
    public class OrderProductConfiguration : IEntityTypeConfiguration<OrderProduct>
    {
        public void Configure(EntityTypeBuilder<OrderProduct> builder)
        {
            // ✅ Define composite primary key
            builder.HasKey(op => new { op.OrderId, op.ProductId });

            // ✅ Configure relationship to Order
            builder.HasOne(op => op.Order)
                   .WithMany(o => o.OrderProducts)
                   .HasForeignKey(op => op.OrderId)
                   .OnDelete(DeleteBehavior.Cascade);

            // ✅ Configure relationship to Product
            builder.HasOne(op => op.Product)
                   .WithMany(p => p.OrderProducts)
                   .HasForeignKey(op => op.ProductId)
                   .OnDelete(DeleteBehavior.Cascade);

            // ✅ Configure Quantity column
            builder.Property(op => op.Quantity)
                   .IsRequired()
                   .HasDefaultValue(1);
        }
    }
}
