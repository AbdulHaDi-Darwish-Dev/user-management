using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id)
                   .HasConversion(
                        id => id.Value,
                        value => ID.From(value)).HasMaxLength(26).IsFixedLength();

            builder.Property(u => u.Username)
                   .HasConversion(
                        u => u.Value,
                        value => new Username(value))
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(u => u.PasswordHash)
                   .HasMaxLength(200)
                   .HasConversion(
                        h => h.Value,
                        value => new PasswordHash(value))
                   .IsRequired();

            builder.Property(u => u.Email)
                   .HasConversion(
                        u => u.Value,
                        value => new Email(value))
                   .HasMaxLength(255)
                   .IsRequired(false);

            builder.Property(u => u.IsEmailVerified)
                   .HasDefaultValue(false)
                   .IsRequired();

            builder.Property(u => u.CreatedAt)
                   .IsRequired();

            builder.Property(u => u.IsDeleted)
                   .HasDefaultValue(false);

            builder.Property(u => u.DeletedAt)
                   .IsRequired(false);

            builder.HasOne(u => u.SecurityProfile)
                   .WithOne(sp => sp.User)
                   .HasForeignKey<UserSecurityProfile>(sp => sp.UserId);

            builder.HasMany(u => u.UserRoles)
                   .WithOne(ur => ur.User)
                   .HasForeignKey(ur => ur.UserId);

            builder.HasIndex(u => u.Email)
                   .IsUnique()
                   .HasFilter("[Email] IS NOT NULL");

            builder.HasIndex(u => u.Username)
                   .IsUnique();

            builder.HasQueryFilter(u => !u.IsDeleted);
        }
    }
}