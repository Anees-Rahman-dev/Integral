using Integral.IdentityService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Domain.Entities
{
    public class User : BaseEntity
    {
        public Guid TenantId { get; set; } //identifies which organization the user belongs to.

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public Tenant Tenant { get; set; } = null!;

        public ICollection<UserRole> UserRoles { get; set; }
            = new List<UserRole>();

        public ICollection<RefreshToken> RefreshTokens { get; set; }
            = new List<RefreshToken>(); //This establishes a one-to-many relationship between a user and refresh tokens.
    }
}
