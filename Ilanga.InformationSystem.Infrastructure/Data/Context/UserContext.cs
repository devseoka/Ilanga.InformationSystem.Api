using Ilanga.InformationSystem.Domain.Contracts;
using System.Security.Claims;

namespace Ilanga.InformationSystem.Infrastructure.Data.Context
{
    public class UserContext(IHttpContextAccessor httpContextAccessor) : IUserContext
    {
        private ClaimsPrincipal User => httpContextAccessor.HttpContext?.User;
        public string TenantId => User?.FindFirstValue(ExtendedClaimTypes.TenantId);

        public IEnumerable<string> Roles => User?
                                            .FindAll(ClaimTypes.Role)
                                            .Select(x => x.Value);

        public bool IsAuthenticated => User?.Identity?.IsAuthenticated == true;

        public bool IsTenant => !string.IsNullOrEmpty(TenantId);
    }
}
