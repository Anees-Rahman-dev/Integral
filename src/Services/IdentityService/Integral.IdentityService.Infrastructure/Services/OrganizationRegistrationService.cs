using Integral.IdentityService.Application.DTOs;
using Integral.IdentityService.Application.Exceptions;
using Integral.IdentityService.Application.Interfaces;
using Integral.IdentityService.Domain.Entities;
using Integral.IdentityService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Infrastructure.Services
{
    public class OrganizationRegistrationService
        : IOrganizationRegistrationService
    {
        private readonly IdentityAuthenticationDbContext _context;

        private readonly IPasswordHasher _passwordHasher;

        public OrganizationRegistrationService(
            IdentityAuthenticationDbContext context,
            IPasswordHasher passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<RegisterOrganizationResponse> RegisterAsync(
            RegisterOrganizationRequest request,
            CancellationToken cancellationToken = default)
        {
            var slug = request.Slug.Trim().ToLowerInvariant();
            var email = request.Email.Trim().ToLowerInvariant();

            // Check whether the organization already exists.
            var tenantExists = await _context.Tenants
                .AnyAsync(t => t.Slug == slug, cancellationToken);

            if (tenantExists)
            {
                throw new ConflictException(
                    "An organization with this slug already exists.");
            }

            // Retrieve the default subscription plan.
            var plan = await _context.Plans
                .SingleOrDefaultAsync(
                    p => p.Id == 1 && p.Name == "Basic",
                    cancellationToken);

            if (plan is null)
            {
                throw new InvalidOperationException(
                    "The default subscription plan is missing.");
            }

            // Retrieve available permissions.
            var permissions = await _context.Permissions
                .ToListAsync(cancellationToken);

            var adminPermissionCodes = new[]
            {
                "employees.view",
                "employees.manage",
                "expenses.submit",
                "expenses.approve.manager",
                "expenses.approve.finance",
                "roles.manage",
                "audit.view",
                "users.manage"
            };

            var adminPermissions = permissions
                .Where(p => adminPermissionCodes.Contains(p.Code))
                .ToList();

            if (adminPermissions.Count != adminPermissionCodes.Length)
            {
                throw new InvalidOperationException(
                    "Required administrator permissions are missing.");
            }

            // Create organization.
            var tenant = new Tenant
            {
                Id = Guid.NewGuid(),
                Name = request.OrganizationName.Trim(),
                Slug = slug,
                PlanId = plan.Id,
                IsActive = true
            };

            // Create administrator.
            var user = new User
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                FullName = request.FullName.Trim(),
                Email = email,
                IsActive = true
            };

            user.PasswordHash = _passwordHasher.HashPassword(
                user, request.Password);

            // Create default organization roles.
            var adminRole = new Role
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                Name = "Admin"
            };

            var managerRole = new Role
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                Name = "Manager"
            };

            var financeRole = new Role
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                Name = "Finance"
            };

            var employeeRole = new Role
            {
                Id = Guid.NewGuid(),
                TenantId = tenant.Id,
                Name = "Employee"
            };

            // Assign administrator role to the first user.
            var userRole = new UserRole
            {
                TenantId = tenant.Id,
                UserId = user.Id,
                RoleId = adminRole.Id
            };

            // Assign permissions to administrator role.
            var rolePermissions = adminPermissions
                .Select(permission => new RolePermission
                {
                    TenantId = tenant.Id,
                    RoleId = adminRole.Id,
                    PermissionId = permission.Id
                })
                .ToList();

            // Track all registration entities.
            _context.Tenants.Add(tenant);
            _context.Users.Add(user);

            _context.Roles.AddRange(
                adminRole,
                managerRole,
                financeRole,
                employeeRole);

            _context.UserRoles.Add(userRole);
            _context.RolePermissions.AddRange(rolePermissions);

            try
            {
                // Persist all changes atomically.
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is PostgresException postgresException
                    && postgresException.SqlState ==
                        PostgresErrorCodes.UniqueViolation)
            {
                throw new ConflictException(
                    "Registration conflicts with an existing record.");
            }

            return new RegisterOrganizationResponse
            {
                TenantId = tenant.Id,
                UserId = user.Id,
                OrganizationName = tenant.Name,
                Slug = tenant.Slug,
                Email = user.Email,
                Plan = plan.Name,
                Role = adminRole.Name
            };
        }
    }
}
