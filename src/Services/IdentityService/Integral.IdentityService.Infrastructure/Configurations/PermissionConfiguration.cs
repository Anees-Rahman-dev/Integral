using Integral.IdentityService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Infrastructure.Configurations
{

    public class PermissionConfiguration
        : IEntityTypeConfiguration<Permission>
    {
        public void Configure(
            EntityTypeBuilder<Permission> builder)
        {
            builder.ToTable("permissions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Code)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.Description)
                .HasMaxLength(250);

            builder.HasIndex(x => x.Code)
                .IsUnique();

            builder.HasData(
                new Permission
                {
                    Id = 1,
                    Code = "employees.view",
                    Description = "View employees"
                },
                new Permission
                {
                    Id = 2,
                    Code = "employees.manage",
                    Description = "Manage employees"
                },
                new Permission
                {
                    Id = 3,
                    Code = "expenses.submit",
                    Description = "Submit expenses"
                },
                new Permission
                {
                    Id = 4,
                    Code = "expenses.approve.manager",
                    Description = "Manager expense approval"
                },
                new Permission
                {
                    Id = 5,
                    Code = "expenses.approve.finance",
                    Description = "Finance expense approval"
                },
                new Permission
                {
                    Id = 6,
                    Code = "roles.manage",
                    Description = "Manage roles and permissions"
                },
                new Permission
                {
                    Id = 7,
                    Code = "audit.view",
                    Description = "View audit logs"
                },
                new Permission
                {
                    Id = 8,
                    Code = "users.manage",
                    Description = "Manage organization users"
                }
            );
        }
    }
}
