using System;
using System.Collections.Generic;
using System.Text;

namespace Integral.IdentityService.Application.DTOs
{
    public class RefreshTokenRequest
    {
        public string RefreshToken { get; set; } = string.Empty;
        //When the access token expires, the frontend sends the refresh token using this DTO.The user does not need to enter their email and password again.
    }
}
