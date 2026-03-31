using Ilanga.InformationSystem.Domain.Models;

namespace Ilanga.InformationSystem.Domain.Contracts.Services
{
    public interface IProductService
    {
        Task<IResponse> FindProductByIdAsync(string id);
        Task<IResponse> ImportAsync(string path, string tenantId);
        Task<IResponse> DeleteAsync(string id);
    }
}
