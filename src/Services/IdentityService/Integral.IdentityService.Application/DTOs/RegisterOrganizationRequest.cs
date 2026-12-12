using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.DTOs
{
    public class RegisterOrganizationRequest
    {
        public string OrganizationName { get; set; } = string.Empty;

        public string Slug { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
