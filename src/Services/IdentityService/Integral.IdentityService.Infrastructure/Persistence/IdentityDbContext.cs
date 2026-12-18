using Integral.IdentityService.Application.Interfaces;
using Integral.IdentityService.Domain.Common;
using Integral.IdentityService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Integral.IdentityService.Infrastructure.Persistence
{
    public class IdentityDbContext : DbContext
    {
        private readonly ITenantContext? _tenantContext;

        public IdentityDbContext(
            DbContextOptions<IdentityDbContext> options,
            ITenantContext tenantContext)
            : base(options)
        {
            _tenantContext = tenantContext;
        }

        protected IdentityDbContext(
            DbContextOptions options)
            : base(options)
        {
        }

        protected virtual bool IsAuthenticationContext => false;

        public Guid? CurrentTenantId =>
            _tenantContext?.TenantId;

        public DbSet<Tenant> Tenants => Set<Tenant>();

        public DbSet<User> Users => Set<User>();

        public DbSet<Role> Roles => Set<Role>();

        public DbSet<UserRole> UserRoles => Set<UserRole>();

        public DbSet<Plan> Plans => Set<Plan>();

        public DbSet<Permission> Permissions => Set<Permission>();

        public DbSet<RolePermission> RolePermissions
            => Set<RolePermission>();

        public DbSet<RefreshToken> RefreshTokens
            => Set<RefreshToken>();

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(IdentityDbContext).Assembly);

            if (IsAuthenticationContext)
                return;

            modelBuilder.Entity<Tenant>()
                .HasQueryFilter(x =>
                    CurrentTenantId != null &&
                    x.Id == CurrentTenantId);

            modelBuilder.Entity<User>()
                .HasQueryFilter(x =>
                    CurrentTenantId != null &&
                    x.TenantId == CurrentTenantId);

            modelBuilder.Entity<Role>()
                .HasQueryFilter(x =>
                    CurrentTenantId != null &&
                    x.TenantId == CurrentTenantId);

            modelBuilder.Entity<UserRole>()
                .HasQueryFilter(x =>
                    CurrentTenantId != null &&
                    x.TenantId == CurrentTenantId);

            modelBuilder.Entity<RolePermission>()
                .HasQueryFilter(x =>
                    CurrentTenantId != null &&
                    x.TenantId == CurrentTenantId);

            modelBuilder.Entity<RefreshToken>()
                .HasQueryFilter(x =>
                    CurrentTenantId != null &&
                    x.TenantId == CurrentTenantId);
        }

        private void EnforceTenantIsolation()
        {
            if (IsAuthenticationContext)
                return;

            ChangeTracker.DetectChanges();

            var entries = ChangeTracker.Entries()
                .Where(entry =>
                    entry.State == EntityState.Added ||
                    entry.State == EntityState.Modified ||
                    entry.State == EntityState.Deleted)
                .ToList();

            foreach (var entry in entries)
            {
                if (entry.Entity is Permission or Plan or Tenant)
                {
                    throw new InvalidOperationException(
                        "Direct modification of shared catalogues " +
                        "or organizations is not allowed.");
                }

                if (entry.Entity is not ITenantOwnedEntity entity)
                    continue;

                var tenantId = CurrentTenantId;

                if (!tenantId.HasValue ||
                    tenantId.Value == Guid.Empty)
                {
                    throw new InvalidOperationException(
                        "A valid tenant context is required.");
                }

                if (entry.State == EntityState.Added)
                {
                    if (entity.TenantId == Guid.Empty)
                    {
                        entity.TenantId = tenantId.Value;
                    }

                    if (entity.TenantId != tenantId.Value)
                    {
                        throw new InvalidOperationException(
                            "Cross-tenant insertion is not allowed.");
                    }
                }
                else
                {
                    var originalTenantId = entry
                        .Property(nameof(ITenantOwnedEntity.TenantId))
                        .OriginalValue;

                    if (entity.TenantId != tenantId.Value ||
                        !Equals(originalTenantId, tenantId.Value))
                    {
                        throw new InvalidOperationException(
                            "Cross-tenant modification is not allowed.");
                    }
                }
            }
        }

        public override int SaveChanges(
            bool acceptAllChangesOnSuccess)
        {
            EnforceTenantIsolation();

            return base.SaveChanges(
                acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(
            bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = default)
        {
            EnforceTenantIsolation();

            return base.SaveChangesAsync(
                acceptAllChangesOnSuccess,
                cancellationToken);
        }
    }
}