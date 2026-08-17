using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using myshop.Entities.Models;

namespace myShop.DAL.Data.Configurations
{
    internal class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(o => o.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(o => o.PhoneNumber)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(o => o.Address)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(o => o.TotalPrice)
                   .HasPrecision(18, 2);

            // Configure the relationship between Order and ApplicationUser
            builder.HasOne(o => o.ApplicationUser)
                   .WithMany()
                   .HasForeignKey(o => o.ApplicationUserId);

            builder.HasIndex(o => new { o.ApplicationUserId, o.OrderDate });


            builder.HasIndex(o => o.Status);
        }
    }
}