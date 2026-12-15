using Integral.IdentityService.Application.Interfaces;
using Integral.IdentityService.Application.Settings;
using Integral.IdentityService.Domain.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
 

namespace Integral.IdentityService.Infrastructure.Security
{
    public class JwtTokenService : IJwtTokenService
    {
        private readonly JwtSettings _settings;

        public JwtTokenService(IOptions<JwtSettings> settings)
        {
            _settings = settings.Value;
        }

        public (string Token, DateTime ExpiresAtUtc)
            GenerateAccessToken(
                User user,
                IEnumerable<string> roles,
                IEnumerable<string> permissions)
        {
            var expiresAtUtc = DateTime.UtcNow
                .AddMinutes(
                    _settings.AccessTokenExpirationMinutes);

            var claims = new List<Claim>
            {
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    user.Id.ToString()),

                new Claim(
                    JwtRegisteredClaimNames.Email,
                    user.Email),

                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString()),

                new Claim(
                    "tenant_id",
                    user.TenantId.ToString())
            };

            claims.AddRange(
                roles.Distinct().Select(role =>
                    new Claim("role", role)));

            claims.AddRange(
                permissions.Distinct().Select(permission =>
                    new Claim("permission", permission)));

            var key = new SymmetricSecurityKey(
                Convert.FromBase64String(_settings.SecretKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiresAtUtc,
                signingCredentials: credentials);

            return (
                new JwtSecurityTokenHandler().WriteToken(token),
                expiresAtUtc);
        }
    }
}
