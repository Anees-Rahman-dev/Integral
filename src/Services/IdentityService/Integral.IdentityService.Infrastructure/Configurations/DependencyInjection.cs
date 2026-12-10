using Integral.IdentityService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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

            return services;
        }
    }
} //Instead of registering every database service directly inside Program.cs, we keep Infrastructure registrations inside the Infrastructure layer.
