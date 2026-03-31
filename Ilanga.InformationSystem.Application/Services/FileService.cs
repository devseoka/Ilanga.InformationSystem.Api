using Ilanga.InformationSystem.Application.ServiceModels.Response;
using Ilanga.InformationSystem.Domain.Contracts;
using Ilanga.InformationSystem.Domain.Contracts.Services;
using Microsoft.Extensions.Configuration;

namespace Ilanga.InformationSystem.Application.Services
{
    public class FileService(IConfiguration configuration) : BaseService(configuration), IFileService
    {
        public async Task<IResponse> UploadAsync(Stream stream,string importFolder,string name,string mimeType,string id)
        {
            if (stream is null || stream.Length < 1)
                return new Response<IEnumerable<string>>
                {
                    Succeeded = false,
                    Value = ["File is required. Import a csv file"]
                };

            var extension = Path.GetExtension(name);
            var originalName = Path.GetFileNameWithoutExtension(name);
            var fileName = $"{originalName}_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}{extension}";

            var directoryPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Uploads",
                importFolder,
                id
            );

            Directory.CreateDirectory(directoryPath);

            var filePath = Path.Combine(directoryPath, fileName);

            await using var fileStream = new FileStream(
                filePath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None
            );

            await stream.CopyToAsync(fileStream);

            if (File.Exists(filePath))
                return new Response<string>
                {
                    Message = $"You have successfully uploaded {fileName} to {importFolder} folder",
                    Value = filePath,
                    Succeeded = true
                };

            return new Response<IEnumerable<string>>
            {
                Value = [$"Failed to upload {fileName} to {importFolder} folder"],
                Succeeded = false
            };
        }

    }
}
