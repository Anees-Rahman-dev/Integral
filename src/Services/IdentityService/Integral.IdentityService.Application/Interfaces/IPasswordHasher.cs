using Integral.IdentityService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.Interfaces
{
    public interface IPasswordHasher
    {
        string HashPassword(User user, string password);

        bool VerifyPassword(User user, string password);
    }
}
