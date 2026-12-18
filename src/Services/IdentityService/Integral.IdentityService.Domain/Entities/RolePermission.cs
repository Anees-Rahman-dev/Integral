using System;
using System.Collections.Generic;
using System.Text;
using Integral.IdentityService.Domain.Common;
namespace Integral.IdentityService.Domain.Entities
{
    public class RolePermission
    {
        public Guid TenantId { get; set; }

        public Guid RoleId { get; set; }

        public int PermissionId { get; set; }

        public Role Role { get; set; } = null!;

        public Permission Permission { get; set; } = null!;
    }
}
