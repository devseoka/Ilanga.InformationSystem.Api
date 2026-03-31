using Ilanga.InformationSystem.Domain.Constants;
using Ilanga.InformationSystem.Domain.Contracts.Services;
using Ilanga.InformationSystem.Domain.Models;
using Ilanga.InformationSystem.Domain.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Ilanga.InformationSystem.Application.Services
{
    public class JwtService(IOptionsMonitor<JwtSettings> options) : IJwtService
    {
        private readonly JwtSettings _settings = options.CurrentValue;
        public string GenerateCode(IList<Claim> additionalClaims, string audience, string tenantId, string username)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(tenantId);
            ArgumentException.ThrowIfNullOrWhiteSpace(audience);
            var claims = new List<Claim>()
            {
                new(JwtRegisteredClaimNames.Aud, audience),
            };
            if(!string.IsNullOrWhiteSpace(tenantId))
                claims.Add(new(ExtendedClaimTypes.TenantId, tenantId));

            if (additionalClaims.Any())
                claims.AddRange(additionalClaims);
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
            
            var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
            
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
