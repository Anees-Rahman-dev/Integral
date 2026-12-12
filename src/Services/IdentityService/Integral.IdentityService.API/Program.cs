using Serilog;
using Serilog.Events;
using Integral.IdentityService.API.Middlewares;
using Integral.IdentityService.Infrastructure.Configurations;
using FluentValidation;
using Integral.IdentityService.Application.Validators;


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
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

builder.Services.AddInfrastructure(
    builder.Configuration);

builder.Services.AddValidatorsFromAssemblyContaining<RegisterOrganizationRequestValidator>();

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseSerilogRequestLogging(); ////It records information about incoming HTTP requests, including the HTTP method, request path, response status code and execution duration.

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
 
app.UseAuthorization();

app.MapControllers();

app.MapHealthChecks("/health");

app.Run();