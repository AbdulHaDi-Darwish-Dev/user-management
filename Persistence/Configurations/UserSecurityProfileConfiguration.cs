using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Persistence.Configurations
{
    public class UserSecurityProfileConfiguration : IEntityTypeConfiguration<UserSecurityProfile>
    {
        public void Configure(EntityTypeBuilder<UserSecurityProfile> builder)
        {
            builder.ToTable("UserSecurityProfile");

            builder.HasKey(sp => sp.UserId);

            builder.Property(sp => sp.UserId)
                   .HasConversion(
                       userId => userId.Value,
                       value => ID.From(value)).HasMaxLength(26).IsFixedLength();

            builder.Property(sp => sp.FailedAttempts).IsRequired();

            builder.Property(sp => sp.LastFailedAtUtc);

            builder.Property(sp => sp.LockUntilUtc);

            builder.HasOne(sp => sp.User)
                   .WithOne(u => u.SecurityProfile)
                   .HasForeignKey<UserSecurityProfile>(sp => sp.UserId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}