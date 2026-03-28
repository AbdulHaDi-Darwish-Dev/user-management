using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Persistence.Configurations
{
    public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.ToTable("Permissions");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Id)
                  .HasConversion(
                       id => id.Value,
                       value => ID.From(value)).HasMaxLength(26).IsFixedLength();

            builder.Property(p => p.PermissionName)
                  .HasConversion(
                       r => r.Value,
                       value => new PermissionName(value)).HasMaxLength(100).IsRequired();

            // Many-to-many via RolePermission
            builder
                .HasMany(p => p.Roles)
                .WithOne(rp => rp.Permission)
                .HasForeignKey(rp => rp.PermissionId);
        }
    }
}