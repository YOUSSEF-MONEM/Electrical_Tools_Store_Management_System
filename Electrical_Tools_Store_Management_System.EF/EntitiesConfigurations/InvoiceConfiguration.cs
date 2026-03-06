using ElectricalToolsStore.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Infrastructure.EntitiesConfigurations
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.ToTable("Invoices");
            builder.HasKey(i => i.Id);

            // ── Properties ────────────────────────────────
            builder.Property(i => i.InvoiceNumber)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(i => i.SubTotal)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(i => i.TaxAmount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(i => i.DiscountAmount)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);

            builder.Property(i => i.TotalAmount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(i => i.IsPaid)
                .HasDefaultValue(false);

            builder.Property(i => i.DueDate)
                .IsRequired();

            builder.Property(i => i.IssuedAt)
                .IsRequired();

            builder.Property(i => i.Notes)
                .HasMaxLength(500);

            // ── Indexes ───────────────────────────────────
            builder.HasIndex(i => i.InvoiceNumber).IsUnique();
            builder.HasIndex(i => i.UserId);
            builder.HasIndex(i => i.OrderId).IsUnique(); // كل Order فاتورة واحدة بس
            builder.HasIndex(i => i.IsPaid);
            builder.HasIndex(i => i.DueDate); // عشان نجيب الـ Overdue بسرعة

            builder.HasOne(i => i.Order)
                   .WithOne(o => o.Invoice)   
                   .HasForeignKey<Invoice>(i => i.OrderId)
                   .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(i => i.User)
                .WithMany(u => u.Invoices)
                .HasForeignKey(i => i.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            //builder.HasOne(i => i.User)
            //    .WithMany()
            //    .HasForeignKey(i => i.UserId)
            //    .OnDelete(DeleteBehavior.Restrict);

            // ── Computed — مش بتتحفظ في الـ DB ──────────
            builder.Ignore(i => i.IsOverdue);
        }
    }
}