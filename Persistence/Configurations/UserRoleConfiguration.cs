using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    internal sealed class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.ToTable("UserRoles");

            builder.HasKey(ur => ur.Id);

            builder.Property(ur => ur.Id)
                   .HasConversion(
                        id => id.Value,
                        value => ID.From(value)).HasMaxLength(26).IsFixedLength().IsRequired();

            builder.Property(ur => ur.UserId)
                   .HasConversion(
                        id => id.Value,
                        value => ID.From(value)).HasMaxLength(26).IsFixedLength().IsRequired();

            builder.Property(ur => ur.RoleId)
                   .HasConversion(
                        id => id.Value,
                        value => ID.From(value)).HasMaxLength(26).IsFixedLength().IsRequired();

            builder.HasOne(ur => ur.User)
                   .WithMany(u => u.UserRoles)
                   .HasForeignKey(ur => ur.UserId);

            builder.HasOne(ur => ur.Role)
                   .WithMany(r => r.UserRoles)
                   .HasForeignKey(ur => ur.RoleId);

            builder.HasIndex(rp => new { rp.UserId, rp.RoleId }).IsUnique();
        }
    }
}