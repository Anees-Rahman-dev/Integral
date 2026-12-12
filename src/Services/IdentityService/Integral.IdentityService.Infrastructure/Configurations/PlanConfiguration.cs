using Integral.IdentityService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Infrastructure.Configurations
{
    public class PlanConfiguration
       : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.ToTable("plans");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(x => x.Name)
                .IsUnique();

            builder.Property(x => x.Price)
                .HasPrecision(18, 2);

            builder.HasData(
                new Plan
                {
                    Id = 1,
                    Name = "Basic",
                    MaxEmployees = 25,
                    MaxUsers = 10,
                    Price = 0
                },
                new Plan
                {
                    Id = 2,
                    Name = "Professional",
                    MaxEmployees = 100,
                    MaxUsers = 50,
                    Price = 999
                },
                new Plan
                {
                    Id = 3,
                    Name = "Enterprise",
                    MaxEmployees = 1000,
                    MaxUsers = 500,
                    Price = 4999
                }
            );
        }
    }

}
