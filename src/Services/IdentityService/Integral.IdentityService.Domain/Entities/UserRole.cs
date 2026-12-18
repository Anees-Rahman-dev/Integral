using System;
using System.Collections.Generic;
using System.Text;
using Integral.IdentityService.Domain.Common;
namespace Integral.IdentityService.Domain.Entities
{
    public class UserRole
    {
        public Guid TenantId { get; set; }

        public Guid UserId { get; set; }

        public Guid RoleId { get; set; }

        public User User { get; set; } = null!;

        public Role Role { get; set; } = null!;
    }
}
