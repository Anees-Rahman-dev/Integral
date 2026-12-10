using Integral.IdentityService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Infrastructure.Configurations
{
    public class UserRoleConfiguration
    : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.ToTable("user_roles");

            builder.HasKey(ur => new
            {
                ur.TenantId,
                ur.UserId,
                ur.RoleId
            });

            builder.HasOne(ur => ur.User)
                .WithMany(u => u.UserRoles)
                .HasForeignKey(ur => new
                {
                    ur.TenantId,
                    ur.UserId
                })
                .HasPrincipalKey(u => new
                {
                    u.TenantId,
                    u.Id
                })
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ur => ur.Role)
                .WithMany(r => r.UserRoles)
                .HasForeignKey(ur => new
                {
                    ur.TenantId,
                    ur.RoleId
                })
                .HasPrincipalKey(r => new
                {
                    r.TenantId,
                    r.Id
                })
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

}