using Ilanga.InformationSystem.Domain.Constants;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Ilanga.InformationSystem.Api.Endpoints
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiBaseController : ControllerBase
    {
        protected bool IsAuthenticated =>
            User?.Identity?.IsAuthenticated == true;

        protected string TenantId =>
            User?.Claims?.FirstOrDefault(x => x.Type == ExtendedClaimTypes.TenantId)?.Value;

        protected bool IsTenantValidated =>
            IsAuthenticated && !string.IsNullOrWhiteSpace(TenantId);
        protected string RequestUrl => $"{Request.Scheme}://{Request.Host.Value}";
    }

}
