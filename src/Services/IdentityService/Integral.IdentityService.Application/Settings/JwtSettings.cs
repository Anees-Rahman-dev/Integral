using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.Settings
{
    public class JwtSettings
    {
        public const string SectionName = "Jwt";
        //	Configuration section identifier
        public string Issuer { get; set; } = string.Empty;
        //Who issued the token
        public string Audience { get; set; } = string.Empty;
        //Who the token is intended for
        public string SecretKey { get; set; } = string.Empty;
        //Used to sign and validate tokens
        public int AccessTokenExpirationMinutes { get; set; } = 15;
        //How long a token remains valid
        public int RefreshTokenExpirationDays { get; set; } = 7;
        public int SessionExpirationDays { get; set; } = 7;
        //The session expiration ensures that continuously refreshing a token cannot keep a user logged in forever.
    }
}
