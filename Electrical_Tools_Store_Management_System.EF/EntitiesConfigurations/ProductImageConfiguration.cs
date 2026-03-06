using ElectricalToolsStore.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectricalToolsStore.Infrastructure.EntitiesConfigurations
{
    public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
    {
        public void Configure(EntityTypeBuilder<ProductImage> builder)
        {
            // ══════════════════════════════════════════════════
            //                    Table
            // ══════════════════════════════════════════════════
            builder.ToTable("ProductImages");
            builder.HasKey(pi => pi.Id);

            // ══════════════════════════════════════════════════
            //                    Properties
            // ══════════════════════════════════════════════════
            builder.Property(pi => pi.ImageURL)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(pi => pi.IsMain)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(pi => pi.DisplayOrder)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(pi => pi.CreatedAt)
                .IsRequired();

            // ══════════════════════════════════════════════════
            //                    Indexes
            // ══════════════════════════════════════════════════

            // ✅ عشان نجيب صور المنتج بسرعة
            builder.HasIndex(pi => pi.ProductId);

            // ✅ عشان نجيب الصورة الرئيسية بسرعة
            builder.HasIndex(pi => new { pi.ProductId, pi.IsMain });
        }
    }
}