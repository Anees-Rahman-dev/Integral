using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.Exceptions
{
    public class InvalidRefreshTokenException : Exception
    {
        public InvalidRefreshTokenException()
            : base("Invalid or expired refresh token.")
        {
        }
    }
}
