using ElectricalToolsStore.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectricalToolsStore.Infrastructure.EntitiesConfigurations
{
    public class CartConfiguration : IEntityTypeConfiguration<Cart>
    {
        public void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.ToTable("Carts");

            builder.HasKey(c => c.Id);

            // ── Properties ────────────────────────────────
            builder.Property(c => c.CreatedAt)
                .IsRequired();

            // ── Indexes ───────────────────────────────────
            // كل User عنده Cart واحدة بس
            builder.HasIndex(c => c.UserId)
                .IsUnique();

            // ── Relationships ─────────────────────────────
            builder.HasOne<User>()
                .WithOne(u => u.Cart)
                .HasForeignKey<Cart>(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade); // لو User اتحذف — الكارت تتحذف

            builder.HasMany(c => c.Items)
                .WithOne(ci => ci.Cart)
                .HasForeignKey(ci => ci.CartId)
                .OnDelete(DeleteBehavior.Cascade); // لو الكارت اتحذفت — الـ Items تتحذف

            // ── Ignored Computed ──────────────────────────
            builder.Ignore(c => c.TotalPrice);
            builder.Ignore(c => c.TotalItems);

            // ── Shadow Property ───────────────────────────
            // ✅ بنحمل الـ _items private field عن طريق backing field
            builder.Navigation(c => c.Items)
                .UsePropertyAccessMode(PropertyAccessMode.Field)
                .HasField("_items");
        }
    }
}
