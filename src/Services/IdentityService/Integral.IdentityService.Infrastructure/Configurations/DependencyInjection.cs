using Integral.IdentityService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Integral.IdentityService.Application.Interfaces;
using Integral.IdentityService.Infrastructure.Security;
using Integral.IdentityService.Infrastructure.Services;

namespace Integral.IdentityService.Infrastructure.Configurations
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString =
                configuration.GetConnectionString("IdentityDatabase")
                ?? throw new InvalidOperationException(
                    "Identity database connection string is missing.");

            services.AddDbContext<IdentityDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddScoped<IPasswordHasher, PasswordHasherService>();

            services.AddScoped<IOrganizationRegistrationService, OrganizationRegistrationService>();

            return services;
        }
    }
} //Instead of registering every database service directly inside Program.cs, we keep Infrastructure registrations inside the Infrastructure layer.
