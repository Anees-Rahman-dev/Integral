using Integral.IdentityService.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Domain.Entities
{
    public class RefreshToken : BaseEntity
    {
        public Guid TenantId { get; set; }

        public Guid UserId { get; set; }

        public Guid SessionId { get; set; } //Groups tokens belonging to the same login session

        public string TokenHash { get; set; } = string.Empty;

        public DateTime ExpiresAtUtc { get; set; }

        public DateTime SessionExpiresAtUtc { get; set; } //Maximum lifetime of the login session

        public DateTime? RevokedAtUtc { get; set; } //Records when a token was invalidated

        public string? ReplacedByTokenHash { get; set; } //Tracks the replacement token after rotation

        public string? RevocationReason { get; set; } //Records why a token was revoked

        public bool IsExpired =>
            DateTime.UtcNow >= ExpiresAtUtc ||
            DateTime.UtcNow >= SessionExpiresAtUtc;

        public bool IsRevoked =>
            RevokedAtUtc.HasValue;

        public bool IsActive =>
            !IsExpired && !IsRevoked;

        public User User { get; set; } = null!;
    }
}
