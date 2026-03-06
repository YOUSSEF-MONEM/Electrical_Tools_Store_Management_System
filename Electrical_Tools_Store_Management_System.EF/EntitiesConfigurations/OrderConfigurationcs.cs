using ElectricalToolsStore.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Infrastructure.EntitiesConfigurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");
            builder.HasKey(o => o.Id);

            // ✅ الـ 4 Enums كـ string
            builder.Property(o => o.Status)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(o => o.OrderType)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(o => o.PaymentMethod)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(o => o.PaymentStatus)
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(o => o.OrderNumber).IsRequired().HasMaxLength(20);
            builder.Property(o => o.SubTotal).HasColumnType("decimal(18,2)");
            builder.Property(o => o.ShippingCost).HasColumnType("decimal(18,2)").HasDefaultValue(0);
            builder.Property(o => o.DiscountAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
            builder.Property(o => o.TotalAmount).HasColumnType("decimal(18,2)");
            builder.Property(o => o.ShippingRecipientName).IsRequired().HasMaxLength(100);
            builder.Property(o => o.ShippingPhone).IsRequired().HasMaxLength(15);
            builder.Property(o => o.ShippingGovernorate).IsRequired().HasMaxLength(50);
            builder.Property(o => o.ShippingCity).IsRequired().HasMaxLength(100);
            builder.Property(o => o.ShippingStreet).IsRequired().HasMaxLength(200);
            builder.Property(o => o.ShippingDetails).HasMaxLength(500);
            builder.Property(o => o.CouponCode).HasMaxLength(50);
            builder.Property(o => o.Notes).HasMaxLength(500);
            builder.Property(o => o.AdminNotes).HasMaxLength(500);

            builder.HasIndex(o => o.OrderNumber).IsUnique();
            builder.HasIndex(o => o.UserId);
            builder.HasIndex(o => o.Status);
            builder.HasIndex(o => o.CreatedAt);

            builder.HasMany(o => o.Items)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);


            builder.Navigation(o => o.Items)
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasField("_items");
        }
    }
}
