using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Persistence.Configurations
{
    internal sealed class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
    {
        public void Configure(EntityTypeBuilder<RolePermission> builder)
        {
            builder.ToTable("RolePermissions");

            // Primary Key
            builder.HasKey(rp => rp.Id);

            builder.Property(rp => rp.Id)
                   .HasConversion(
                        id => id.Value,
                        value => ID.From(value)).HasMaxLength(26).IsFixedLength().IsRequired();

            // RoleId
            builder.Property(rp => rp.RoleId)
                   .HasConversion(
                        id => id.Value,
                        value => ID.From(value)).HasMaxLength(26).IsFixedLength().IsRequired();

            // PermissionId
            builder.Property(rp => rp.PermissionId)
                   .HasConversion(
                        id => id.Value,
                        value => ID.From(value)).HasMaxLength(26).IsFixedLength().IsRequired();

            // العلاقة مع Role
            builder.HasOne(rp => rp.Role)
                   .WithMany(r => r.Permissions)
                   .HasForeignKey(rp => rp.RoleId);

            // العلاقة مع Permission
            builder.HasOne(rp => rp.Permission)
                   .WithMany(p => p.Roles)
                   .HasForeignKey(rp => rp.PermissionId);

            // منع تكرار نفس الصلاحية للدور
            builder.HasIndex(rp => new { rp.RoleId, rp.PermissionId }).IsUnique();
        }
    }
}