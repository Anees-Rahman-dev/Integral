using Integral.IdentityService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Principal;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace Integral.IdentityService.Application.DTOs
{
    public class LoginRequest
    {
        public string Slug { get; set; } = string.Empty;
        //Integral is a multi-tenant application.Two organizations can have users with the same email address.
        //The slug helps us identify which organization the user is attempting to access.
        public string Email { get; set; } = string.Empty;

        public string Password { get; set; } = string.Empty;
    }
}
