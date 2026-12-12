using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message)
            : base(message)
        {
        }
    }
}
//Why custom exceptions?
//Different business failures should return appropriate HTTP status codes instead of returning 500 Internal Server Error for everything.
