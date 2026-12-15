using Integral.IdentityService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.Interfaces
{
    public interface IJwtTokenService
    {
//Notice that this method returns two values using a C# tuple:
//- The generated JWT token.
//- The token expiration time.
        (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(
            User user,
            IEnumerable<string> roles,
            IEnumerable<string> permissions);
    }
}
