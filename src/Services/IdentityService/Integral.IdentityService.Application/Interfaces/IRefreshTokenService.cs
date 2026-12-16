using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.Interfaces
{
    public interface IRefreshTokenService
    {
        string GenerateToken();

        string HashToken(string token);
    }
}
