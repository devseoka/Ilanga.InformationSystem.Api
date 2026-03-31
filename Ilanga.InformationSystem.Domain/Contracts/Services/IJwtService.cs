using System.Security.Claims;

namespace Ilanga.InformationSystem.Domain.Contracts.Services
{
    public interface IJwtService
    {
        string GenerateCode(IList<Claim> additionalClaims, string audience, string tenantId, string username);
    }
}
