namespace Ilanga.InformationSystem.Domain.Contracts.Services
{
    public interface IManufactureService
    {
        Task<IResponse> ImportAsync(string path, string tenantId);
        Task<IResponse> GetManufactures();
        Task<IResponse> GetManufactures(int page, int size);
        Task<IResponse> GetManufactureById(string id);
        Task<IResponse> Delete(string id);
    }
}
