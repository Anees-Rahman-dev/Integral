using Integral.IdentityService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Domain.Entities
{
    public class Role : BaseEntity
    {
        public Guid TenantId { get; set; }

        public string Name { get; set; } = string.Empty;

        public Tenant Tenant { get; set; } = null!;

        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();

        public ICollection<RolePermission> RolePermissions { get; set; }
    = new List<RolePermission>();
    }
}
