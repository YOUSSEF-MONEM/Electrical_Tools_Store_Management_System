using ElectricalToolsStore.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Infrastructure.EntitiesConfigurations
{
    public class BrandConfiguration : IEntityTypeConfiguration<Brand>
    {
        public void Configure(EntityTypeBuilder<Brand> builder)
        {
            // ══════════════════════════════════════════════════
            //                    Table
            // ══════════════════════════════════════════════════
            builder.ToTable("Brands");
            builder.HasKey(b => b.Id);

            // ══════════════════════════════════════════════════
            //                    Properties
            // ══════════════════════════════════════════════════
            builder.Property(b => b.BrandName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(b => b.Description)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(b => b.CreatedAt)
                .IsRequired();

            builder.Property(b => b.UpdatedAt)
                .IsRequired(false);

            // ══════════════════════════════════════════════════
            //                    Indexes
            // ══════════════════════════════════════════════════

            // ✅ BrandName unique — مينفعش يتسجل نفس الـ Brand مرتين
            builder.HasIndex(b => b.BrandName)
                .IsUnique();

            // ══════════════════════════════════════════════════
            //                  Relationships
            // ══════════════════════════════════════════════════

            // العلاقة مع الـ Products موجودة في الـ ProductConfiguration
            // مش محتاج تعيد تعريفها هنا
        }
    }
}
