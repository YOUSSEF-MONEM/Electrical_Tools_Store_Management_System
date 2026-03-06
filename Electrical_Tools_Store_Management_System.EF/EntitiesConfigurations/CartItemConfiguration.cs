using ElectricalToolsStore.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectricalToolsStore.Infrastructure.EntitiesConfigurations
{
    public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
    {
        public void Configure(EntityTypeBuilder<CartItem> builder)
        {
            builder.ToTable("CartItems");

            builder.HasKey(ci => ci.Id);

            // ── Properties ────────────────────────────────
            builder.Property(ci => ci.Quantity)
                .IsRequired()
                .HasColumnType("decimal(10,3)"); // بيسمح بكميات زي 1.5 متر

            builder.Property(ci => ci.UnitPrice)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(ci => ci.AddedAt)
                .IsRequired();

            // ── Indexes ───────────────────────────────────
            // ✅ نفس المنتج في نفس الكارت مرة واحدة بس
            builder.HasIndex(ci => new { ci.CartId, ci.ProductId })
                .IsUnique();

            // ── Relationships ─────────────────────────────
            builder.HasOne(ci => ci.Product)
                .WithMany()
                .HasForeignKey(ci => ci.ProductId)
                .OnDelete(DeleteBehavior.Restrict); // ✅ منحذفش Product وهو موجود في كارت

            // ── Ignored Computed ──────────────────────────
            builder.Ignore(ci => ci.SubTotal);
        }
    }
}