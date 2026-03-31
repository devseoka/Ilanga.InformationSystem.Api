using Microsoft.Extensions.Configuration;

namespace Ilanga.InformationSystem.Domain.Contracts.Services
{
    public abstract class BaseService(IConfiguration configuration)
    {
        private readonly IConfiguration _configuration = configuration;
        protected  string SpreadSheetConnectionString => _configuration.GetConnectionString("SpreadSheetConnection");
    }
}
