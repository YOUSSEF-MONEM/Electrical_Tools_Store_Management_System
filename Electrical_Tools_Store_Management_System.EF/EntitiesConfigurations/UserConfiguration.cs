using ElectricalToolsStore.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectricalToolsStore.Infrastructure.EntitiesConfigurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // ══════════════════════════════════════════════════
            //                    Table
            // ══════════════════════════════════════════════════
            builder.ToTable("Users");
            builder.HasKey(u => u.Id);

            // ══════════════════════════════════════════════════
            //                    Properties
            // ══════════════════════════════════════════════════
            builder.Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(u => u.Password)
                .IsRequired()
                .HasMaxLength(256); // BCrypt hash دايماً 60 حرف بس 256 عشان نضمن

            builder.Property(u => u.Phone)
                .IsRequired()
                .HasMaxLength(11);

            builder.Property(u => u.BirthDate)
                .IsRequired();

            builder.Property(u => u.ProfileImageUrl)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(u => u.CreatedAt)
                .IsRequired();

            builder.Property(u => u.UpdatedAt)
                .IsRequired(false);

            // ══════════════════════════════════════════════════
            //                    Owned Types
            // ══════════════════════════════════════════════════

            // ✅ Address هي Value Object — مش ليها table لوحدها
            // بتتحفظ كـ columns جوه جدول الـ Users
            builder.OwnsOne(u => u.Address, address =>
            {
                address.Property(a => a.Governorate)
                    .IsRequired().HasMaxLength(100).HasColumnName("Governorate");

                address.Property(a => a.City)
                    .IsRequired().HasMaxLength(100).HasColumnName("City");

                address.Property(a => a.NeighborhoodOrVillage)
                    .IsRequired().HasMaxLength(100).HasColumnName("NeighborhoodOrVillage");

                address.Property(a => a.Street)
                    .IsRequired().HasMaxLength(200).HasColumnName("Street");

                address.Property(a => a.BuildingNumber)
                    .IsRequired().HasMaxLength(10).HasColumnName("BuildingNumber");

                address.Property(a => a.FloorNumber)
                    .IsRequired(false).HasMaxLength(10).HasColumnName("FloorNumber");

                address.Property(a => a.ApartmentNumber)
                    .IsRequired(false).HasMaxLength(10).HasColumnName("ApartmentNumber");
            });

            // ══════════════════════════════════════════════════
            //                    Indexes
            // ══════════════════════════════════════════════════

            // Email unique — مينفعش يتسجل نفس الإيميل مرتين
            builder.HasIndex(u => u.Email)
                .IsUnique();

            // Phone unique — مينفعش يتسجل نفس الرقم مرتين
            builder.HasIndex(u => u.Phone)
                .IsUnique();

            // ══════════════════════════════════════════════════
            //                  Relationships
            // ══════════════════════════════════════════════════

            builder.HasMany(u => u.MyRoles)
                .WithOne(r => r.User)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade); // لو الـ user اتحذف، roles بتتحذف معاه

            builder.HasMany(u => u.RefreshTokens)
                .WithOne(t => t.User)
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Cascade); // لو الـ user اتحذف، tokens بتتحذف معاه


            // ══════════════════════════════════════════════════
            //           Ignore Computed Properties
            // ══════════════════════════════════════════════════

            builder.Ignore(u => u.FullName);
            builder.Ignore(u => u.Age);
        }
    }
}