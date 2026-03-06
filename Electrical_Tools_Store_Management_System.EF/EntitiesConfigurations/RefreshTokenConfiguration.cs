using ElectricalToolsStore.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectricalToolsStore.Infrastructure.EntitiesConfigurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            // ══════════════════════════════════════════════════
            //                    Table
            // ══════════════════════════════════════════════════
            builder.ToTable("RefreshTokens");
            builder.HasKey(t => t.Id);

            // ══════════════════════════════════════════════════
            //                    Properties
            // ══════════════════════════════════════════════════
            builder.Property(t => t.Token)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(t => t.ExpiresOn)
                .IsRequired();

            builder.Property(t => t.CreatedOn)
                .IsRequired();

            builder.Property(t => t.RevokedOn)
                .IsRequired(false);

            // ══════════════════════════════════════════════════
            //                    Indexes
            // ══════════════════════════════════════════════════

            // ✅ بنبحث بالـ Token كتير في الـ AuthService فمحتاجين index عليه
            builder.HasIndex(t => t.Token)
                .IsUnique();

            // ✅ عشان نجيب كل tokens الـ user بسرعة
            builder.HasIndex(t => t.UserId);

            // ══════════════════════════════════════════════════
            //           Ignore Computed Properties
            // ══════════════════════════════════════════════════
            builder.Ignore(t => t.IsExpired);
            builder.Ignore(t => t.IsActive);
        }
    }
}