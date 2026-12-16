using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.DTOs
{
    public class LogoutRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
        //: Identifies the session that needs to be revoked when the user logs out.
    }
}
