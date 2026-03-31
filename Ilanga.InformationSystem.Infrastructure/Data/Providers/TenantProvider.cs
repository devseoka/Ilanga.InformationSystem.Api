using Ilanga.InformationSystem.Domain.Constants;
using Ilanga.InformationSystem.Domain.Contracts;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Ilanga.InformationSystem.Infrastructure.Data.Configurations.Providers
{
    public sealed class TenantProvider(IHttpContextAccessor context) : ITenantProvider
    {
        public string LTenant =>
             context
            .HttpContext?
            .User?
            .FindFirstValue(ExtendedClaimTypes.TenantId);

        public bool IsResolved => !string.IsNullOrWhiteSpace(LTenant);
    }
}
