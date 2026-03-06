using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ElectricalToolsStore.Infrastructure.EntitiesConfigurations
{
    public class UserRolesConfiguration : IEntityTypeConfiguration<UserRoles>
    {
        public void Configure(EntityTypeBuilder<UserRoles> builder)
        {
            builder.ToTable("UserRoles");

            // ✅ Composite Key — نفس الـ User ممكن يكون عنده أكتر من role
            // بس مينفعش يكون عنده نفس الـ role مرتين
            builder.HasKey(r => new { r.UserId, r.Role });

            builder.Property(r => r.Role)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(50);
        }
    }
}