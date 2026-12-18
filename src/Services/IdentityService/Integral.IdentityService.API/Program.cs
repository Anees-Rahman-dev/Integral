using FluentValidation;
using Integral.IdentityService.API.Middlewares;
using Integral.IdentityService.Application.Settings;
using Integral.IdentityService.Application.Validators;
using Integral.IdentityService.Domain.Entities;
using Integral.IdentityService.Infrastructure.Configurations;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Events;
using Microsoft.OpenApi;
using Microsoft.AspNetCore.Authorization;
using Integral.IdentityService.API.Authorization;
using Integral.IdentityService.API.Services;
using Integral.IdentityService.Application.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .MinimumLevel.Information()
        .MinimumLevel.Override("Microsoft.AspNetCore.Hosting", LogEventLevel.Warning)
        .MinimumLevel.Override("Microsoft.AspNetCore.Mvc", LogEventLevel.Warning)
        .MinimumLevel.Override("Microsoft.AspNetCore.Routing", LogEventLevel.Warning)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("ServiceName", "IdentityService")
        .WriteTo.Console(
    outputTemplate:
    "[{Timestamp:HH:mm:ss} {Level:u3}] " +
    "[{ServiceName}] [{CorrelationId}] " +
    "{Message:lj}{NewLine}{Exception}");
});

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) => //Adds JWT Bearer support to OpenAPI documentation
    {
        document.Components ??= new OpenApiComponents(); 

        document.Components.SecuritySchemes ??=
            new Dictionary<string, IOpenApiSecurityScheme>();

        document.Components.SecuritySchemes["Bearer"] =
            new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Enter your JWT access token."
            };

        return Task.CompletedTask;
    });

    options.AddOperationTransformer((operation, context, cancellationToken) =>
    {
        var metadata = context.Description
            .ActionDescriptor.EndpointMetadata;

        var requiresAuthorization =
            metadata.OfType<IAuthorizeData>().Any();

        var allowsAnonymous =
            metadata.OfType<IAllowAnonymous>().Any();

        if (requiresAuthorization && !allowsAnonymous)
        {
            operation.Security ??= new List<OpenApiSecurityRequirement>();

            operation.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", context.Document)] =
                     new List<string>()
            });
        }

        return Task.CompletedTask;
    });
});
builder.Services.AddHealthChecks();


//https://localhost:7180/swagger

builder.Services.AddInfrastructure(
    builder.Configuration);

builder.Services.AddValidatorsFromAssemblyContaining<RegisterOrganizationRequestValidator>();

builder.Services.AddAuthentication(
    JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer();

builder.Services
    .AddOptions<JwtBearerOptions>(
        JwtBearerDefaults.AuthenticationScheme)
    .Configure<IOptions<JwtSettings>>((options, jwtOptions) =>
    {
        var jwtSettings = jwtOptions.Value;

        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtSettings.Issuer,

                ValidateAudience = true,
                ValidAudience = jwtSettings.Audience,

                ValidateLifetime = true,

                ValidateIssuerSigningKey = true,

                IssuerSigningKey = new SymmetricSecurityKey(
                    Convert.FromBase64String(
                        jwtSettings.SecretKey)),

                ClockSkew = TimeSpan.Zero
            };
    //We are now configuring ASP.NET Core to accept and validate those tokens when users access protected endpoints.
    });

builder.Services.AddAuthorization();

builder.Services.AddSingleton< ////Does not store request-specific information
    IAuthorizationPolicyProvider,
    PermissionPolicyProvider>(); 

builder.Services.AddSingleton< //Stateless permission evaluation
    IAuthorizationHandler,
    PermissionAuthorizationHandler>();

builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped< //Associated with the current HTTP request
    ICurrentUserContext,
    CurrentUserContext>();

builder.Services.AddScoped<ITenantContext>(provider => //Reuses the current user context
    provider.GetRequiredService<ICurrentUserContext>());



var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseSerilogRequestLogging(); ////It records information about incoming HTTP requests, including the HTTP method, request path, response status code and execution duration.

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); //Generates and exposes API documentation

    app.UseSwaggerUI(options => //	Provides an interactive browser interface
    {
        options.SwaggerEndpoint( 
            "/openapi/v1.json",
            "Integral Identity Service v1");

        options.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health");

app.Run();