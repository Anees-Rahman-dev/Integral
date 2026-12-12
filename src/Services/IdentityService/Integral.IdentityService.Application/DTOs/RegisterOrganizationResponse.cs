using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.DTOs
{
    public class RegisterOrganizationResponse
    {
        public Guid TenantId { get; set; }

        public Guid UserId { get; set; }

        public string OrganizationName { get; set; } = string.Empty;

        public string Slug { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Plan { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }

    //Why separate request and response DTOs?

//The client should only receive the information it needs.We must never expose the password or password hash in the registration response.
}
