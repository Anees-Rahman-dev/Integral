using Integral.IdentityService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Infrastructure.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(
            EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("refresh_tokens");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.TokenHash)
                .IsRequired()
                .HasMaxLength(64);

            builder.HasIndex(x => x.TokenHash)
                .IsUnique(); //Ensures that the same token hash cannot be stored twice and makes token lookups efficient.

            builder.Property(x => x.ReplacedByTokenHash)
                .HasMaxLength(64);

            builder.Property(x => x.RevocationReason)
                .HasMaxLength(250);

            builder.Property(x => x.ExpiresAtUtc)
                .IsRequired();

            builder.Property(x => x.SessionExpiresAtUtc)
                .IsRequired();

            builder.HasIndex(x => new //This prevents a refresh token from being associated with a user belonging to a different organization at the database level.
            {
                x.TenantId,
                x.UserId
            });

            builder.HasIndex(x => new
            {
                x.TenantId,
                x.UserId,
                x.SessionId
            });

            builder.HasOne(x => x.User)
                .WithMany(x => x.RefreshTokens)
                .HasForeignKey(x => new
                {
                    x.TenantId,
                    x.UserId
                })
                .HasPrincipalKey(x => new
                {
                    x.TenantId,
                    x.Id
                })
                .OnDelete(DeleteBehavior.Restrict);

            builder.Ignore(x => x.IsExpired);

            builder.Ignore(x => x.IsRevoked);

            builder.Ignore(x => x.IsActive);
        }
    }
}
