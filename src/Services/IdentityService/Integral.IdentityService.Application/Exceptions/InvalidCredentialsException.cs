using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.Exceptions
{
    public class InvalidCredentialsException : Exception
    {
        public InvalidCredentialsException()
            : base("Invalid organization, email or password.")
        {
        }
    }
}
