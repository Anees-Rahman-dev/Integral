using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.DTOs
{
    public class LoginResponse
    {
        public Guid UserId { get; set; }

        public Guid TenantId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string OrganizationName { get; set; } = string.Empty;

        public string AccessToken { get; set; } = string.Empty;

        public DateTime ExpiresAtUtc { get; set; }

        public string RefreshToken { get; set; } = string.Empty;
        //Obtain a new access token without logging in again.
        public DateTime RefreshTokenExpiresAtUtc { get; set; }
        ///When the refresh token becomes invalid.
        public Guid SessionId { get; set; }
        //Unique identifier for the login session.
        public DateTime SessionExpiresAtUtc { get; set; }
        //Maximum lifetime of the entire session.
        public List<string> Roles { get; set; } = new();

        public List<string> Permissions { get; set; } = new();
    }
    //This DTO defines the information returned to our frontend after successful authentication.
}
