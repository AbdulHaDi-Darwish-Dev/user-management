using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Persistence.Configurations
{
    internal sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            // اسم الجدول
            builder.ToTable("Roles");

            // المفتاح الأساسي
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Id)
                   .HasConversion(
                        id => id.Value,
                        value => ID.From(value)).HasMaxLength(26).IsFixedLength();

            // RoleName (ValueObject)
            builder.Property(r => r.RoleName)
                   .HasConversion(
                        r => r.Value,
                        value => new RoleName(value)).HasMaxLength(50).IsRequired();

            // منع تكرار اسم الدور
            builder.HasIndex(r => r.RoleName).IsUnique();

            // العلاقة مع Users
            builder.HasMany(r => r.Users)
                   .WithOne(u => u.Role)
                   .HasForeignKey(u => u.RoleId);

            // العلاقة مع RolePermission
            builder.HasMany(r => r.Permissions)
                   .WithOne(rp => rp.Role)
                   .HasForeignKey(rp => rp.RoleId);
        }
    }
}