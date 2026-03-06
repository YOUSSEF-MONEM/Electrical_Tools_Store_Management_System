using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectricalToolsStore.Infrastructure.EntitiesConfigurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            // ══════════════════════════════════════════════════
            //                    Table
            // ══════════════════════════════════════════════════
            builder.ToTable("Products");
            builder.HasKey(p => p.Id);

            // ══════════════════════════════════════════════════
            //                    Properties
            // ══════════════════════════════════════════════════
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Description)
                .IsRequired()
                .HasMaxLength(2000);

            // الأسعار
            builder.Property(p => p.Price)
                .IsRequired()
                .HasColumnType("decimal(18,2)");


            //builder.Property(p => p.MinWholesaleQty)
            //    .IsRequired()
            //    .HasDefaultValue(1);

            // الخصم
            builder.Property(p => p.DiscountPercentage)
                .IsRequired()
                .HasColumnType("decimal(5,2)")
                .HasDefaultValue(0);

            // المخزون
            builder.Property(p => p.StockQuantity)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(p => p.LowStockThreshold)
                .IsRequired()
                .HasDefaultValue(10);

            // الباركود
            builder.Property(p => p.Barcode)
                .HasMaxLength(50)
                .IsRequired(false);

            // الوحدة — بنحفظها كـ string عشان تبقى readable في الـ DB
            builder.Property(p => p.UnitOfMeasurement)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);

            // الوسائط
            builder.Property(p => p.ProductVideoURL)
                .HasMaxLength(500)
                .IsRequired(false);

            // الحالة
            builder.Property(p => p.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(p => p.IsFeatured)
                .IsRequired()
                .HasDefaultValue(false);

            // التواريخ
            builder.Property(p => p.CreatedAt)
                .IsRequired();

            builder.Property(p => p.UpdatedAt)
                .IsRequired(false);

            // ══════════════════════════════════════════════════
            //                    Indexes
            // ══════════════════════════════════════════════════

            // عشان البحث بالاسم يبقى سريع
            builder.HasIndex(p => p.Name);

            // الباركود unique لو موجود
            builder.HasIndex(p => p.Barcode)
                .IsUnique()
                .HasFilter("[Barcode] IS NOT NULL");

            // عشان فلترة المنتجات النشطة والمميزة تبقى سريعة
            builder.HasIndex(p => p.IsActive);
            builder.HasIndex(p => p.IsFeatured);

            // ══════════════════════════════════════════════════
            //                  Relationships
            // ══════════════════════════════════════════════════

            builder.HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict); // منحذفش الـ category لو فيها products

            builder.HasOne(p => p.Brand)
                .WithMany(b => b.Products)
                .HasForeignKey(p => p.BrandId)
                .OnDelete(DeleteBehavior.Restrict); // منحذفش الـ brand لو فيها products

            builder.HasMany(p => p.ProductImages)
                .WithOne(pi => pi.Product)
                .HasForeignKey(pi => pi.ProductId)
                .OnDelete(DeleteBehavior.Cascade); // لو المنتج اتحذف، صوره تتحذف معاه

            // ══════════════════════════════════════════════════
            //           Ignore Computed Properties
            // ══════════════════════════════════════════════════

            // دي computed properties ومش هنحتفظ بيها في الـ DB
            builder.Ignore(p => p.FinalPrice);
            //builder.Ignore(p => p.FinalWholesalePrice);
            builder.Ignore(p => p.IsInStock);
            builder.Ignore(p => p.IsLowStock);
        }
    }
}