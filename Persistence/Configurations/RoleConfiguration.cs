using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    internal sealed class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Id)
                   .HasConversion(
                        id => id.Value,
                        value => ID.From(value)).HasMaxLength(26).IsFixedLength();

            builder.Property(r => r.RoleName)
                   .HasConversion(
                        r => r.Value,
                        value => new RoleName(value)).HasMaxLength(50).IsRequired();

            builder.Property(r => r.RoleLevel)
                  .HasConversion(
                       r => r.Value,
                       value => RoleLevel.Create(value));


            builder.HasIndex(r => r.RoleName).IsUnique();

            builder.HasMany(r => r.RolePermissions)
                   .WithOne(rp => rp.Role)
                   .HasForeignKey(rp => rp.RoleId);

            builder.HasMany(r => r.UserRoles)
                   .WithOne(ur => ur.Role)
                   .HasForeignKey(ur => ur.RoleId);
        }
    }
}