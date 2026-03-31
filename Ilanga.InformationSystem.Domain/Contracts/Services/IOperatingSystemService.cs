namespace Ilanga.InformationSystem.Domain.Contracts.Services
{
    public interface IOperatingSystemService
    {
        Task<IResponse> ImportAsync(string path, string tenantId);
        Task<IResponse> FindByIdAsync(string id);
        Task<IResponse> Delete(string id);
        Task<IResponse> GetOperatingSystem();

    }
}
