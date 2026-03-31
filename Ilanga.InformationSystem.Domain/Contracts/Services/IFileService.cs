namespace Ilanga.InformationSystem.Domain.Contracts.Services
{
    public interface IFileService
    {
        public Task<IResponse> UploadAsync(Stream stream, string importFolder, string name, string mimeType, string id);
    }
}
