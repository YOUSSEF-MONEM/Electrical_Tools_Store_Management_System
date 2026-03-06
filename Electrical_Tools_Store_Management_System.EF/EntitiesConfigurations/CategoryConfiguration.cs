using ElectricalToolsStore.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectricalToolsStore.Infrastructure.EntitiesConfigurations
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            // ══════════════════════════════════════════════════
            //                    Table
            // ══════════════════════════════════════════════════
            builder.ToTable("Categories");
            builder.HasKey(c => c.Id);

            // ══════════════════════════════════════════════════
            //                    Properties
            // ══════════════════════════════════════════════════
            builder.Property(c => c.CategoryName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(c => c.CategoryDescription)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(c => c.ParentCategoryId)
                .IsRequired(false);

            builder.Property(c => c.CreatedAt)
                .IsRequired();

            builder.Property(c => c.UpdatedAt)
                .IsRequired(false);

            // ══════════════════════════════════════════════════
            //                    Indexes
            // ══════════════════════════════════════════════════

            // ✅ عشان مينفعش يتسجل نفس الاسم مرتين
            builder.HasIndex(c => c.CategoryName)
                .IsUnique();

            // ══════════════════════════════════════════════════
            //                  Relationships
            // ══════════════════════════════════════════════════

            // ✅ Self-referencing: Category لها ParentCategory وSubCategories
            builder.HasOne(c => c.ParentCategory)
                .WithMany(c => c.SubCategories)
                .HasForeignKey(c => c.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict); // ✅ منحذفش parent وجواه subcategories


            // العلاقة مع الـ Products موجودة في الـ ProductConfiguration
            // مش محتاج تعيد تعريفها هنا
        }
    }
}