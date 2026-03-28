using Domain.Entities;
using Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations
{
    internal sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Id)
                   .HasConversion(
                        id => id.Value,
                        value => ID.From(value)).HasMaxLength(26).IsFixedLength();

            builder.Property(r => r.UserId)
                  .HasConversion(
                       id => id.Value,
                       value => ID.From(value)).HasMaxLength(26).IsFixedLength().IsRequired();

            builder.Property(t => t.Token)
                    .HasConversion(
                         t => t.Value,
                         value => new Token(value)).HasMaxLength(100).IsRequired();

            builder.Property(t => t.CreatedAt).IsRequired();

            builder.Property(t => t.IsRevoked).IsRequired();

            builder.Property(t => t.ExpiresAt).IsRequired();

            builder.HasOne(t => t.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(t => t.UserId);
        }
    }
}