using Integral.IdentityService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Integral.IdentityService.Application.Settings;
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

            services.AddDbContext<IdentityAuthenticationDbContext>(
                options => options.UseNpgsql(connectionString));

            services.AddScoped<IPasswordHasher, PasswordHasherService>();

            services.AddScoped<IOrganizationRegistrationService, OrganizationRegistrationService>();

            services.AddOptions<JwtSettings>()
           .Bind(configuration.GetSection(JwtSettings.SectionName))
           .Validate(settings =>
           !string.IsNullOrWhiteSpace(settings.Issuer) &&
           !string.IsNullOrWhiteSpace(settings.Audience),
           "JWT issuer and audience are required.")
           .Validate(settings =>
    {
        try
        {
            return Convert.FromBase64String(
                settings.SecretKey).Length >= 32;
        }
        catch (FormatException)
        {
            return false;
        }
    },     "JWT signing key must contain at least 32 random bytes.")
           .Validate(settings =>
            settings.AccessTokenExpirationMinutes > 0,
            "JWT expiration must be greater than zero.")
            .ValidateOnStart();

            services.AddScoped<IJwtTokenService, JwtTokenService>();

            services.AddScoped<IAuthenticationService, AuthenticationService>();

            services.AddScoped<IRefreshTokenService, RefreshTokenService>();

            services.AddScoped<IUserManagementService,UserManagementService>();

            services.AddScoped<ManagementAccessGuard>();

            services.AddScoped<IRoleManagementService,RoleManagementService>();



            return services;
        }
    }
} //Instead of registering every database service directly inside Program.cs, we keep Infrastructure registrations inside the Infrastructure layer.
