using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Persistence.Configurations
{
    internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // اسم الجدول
            builder.ToTable("Users");

            // المفتاح الأساسي
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id)
                   .HasConversion(
                        id => id.Value,
                        value => ID.From(value)).HasMaxLength(26).IsFixedLength();

            // Username
            builder.Property(u => u.Username)
                   .HasConversion(
                        u => u.Value,
                        value => new Username(value))
                   .HasMaxLength(100)
                   .IsRequired();

            // PasswordHash
            builder.Property(u => u.PasswordHash)
                   .HasMaxLength(200)
                   .HasConversion(
                        h => h.Value,
                        value => new PasswordHash(value))
                   .IsRequired();

            // CreatedAt
            builder.Property(u => u.CreatedAt)
                   .IsRequired();

            // RoleId (Foreign Key)
            builder.Property(u => u.RoleId)
                   .HasConversion(
                        id => id.Value,
                        value => ID.From(value)).HasMaxLength(26).IsFixedLength().IsRequired();

            // العلاقة مع Role (Many Users → One Role)
            builder.HasOne(u => u.Role)
                   .WithMany(r => r.Users)
                   .HasForeignKey(u => u.RoleId);

            // العلاقة مع SecurityProfile (One to One)
            builder.HasOne(u => u.SecurityProfile)
                   .WithOne(sp => sp.User)
                   .HasForeignKey<UserSecurityProfile>(sp => sp.UserId);
        }
    }
}