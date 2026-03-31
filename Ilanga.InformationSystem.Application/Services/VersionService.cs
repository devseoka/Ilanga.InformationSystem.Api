using Ilanga.InformationSystem.Application.ServiceModels;
using Ilanga.InformationSystem.Application.ServiceModels.Response;
using Ilanga.InformationSystem.Domain.Contracts;
using Ilanga.InformationSystem.Domain.Contracts.Repository;
using Ilanga.InformationSystem.Domain.Contracts.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.FileIO;

namespace Ilanga.InformationSystem.Application.Services
{
    public class VersionService(IVersionRepository versionRepository, IOSRepository operatingSystemRepository) : IVersionService
    {
        private IQueryable<VersionSM> Versions => versionRepository
            .Versions.Select(x => new VersionSM { 
                Id = x.Id,
                Name = x.Name,
                DateCreated = x.CreatedAt,
                LastUpdated = x.UpdatedAt,
                ReleaseDate = x.ReleaseDate,
                IsDeleted = x.IsDeleted,
                OperatingSystemId = x.LOperatingSystem
            });
        public async Task<IResponse> Delete(string id)
        {
            var version = await versionRepository.Versions.FirstOrDefaultAsync(x => x.Id == id);
            if (version is null)
                return new Response<IEnumerable<string>> { Value = ["Selected version does not exists"], Succeeded = false };
            await versionRepository.Delete(version);

            return new Response<VersionSM> { Message = $"Successfully deleted at {version.Name}", Succeeded = true };
        }

        public async Task<IResponse> FindByIdAsync(string id)
        {
            var version = await Versions.FirstOrDefaultAsync(m => m.Id == id);
            if (version is null)
                return new Response<IEnumerable<string>> { Value = ["Selected version does not exists"], Succeeded = false };
            return new Response<VersionSM> { Value = version, Succeeded = true };
        }

        public async Task<IResponse> ImportAsync(string path, string tenantId)
        {
            await using var fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, true);
            using var reader = new StreamReader(fileStream);
            using var parser = new TextFieldParser(reader)
            {
                TextFieldType = FieldType.Delimited,
                Delimiters = [","],
                HasFieldsEnclosedInQuotes = true
            };

            if (!parser.EndOfData)
                parser.ReadLine();
            int counter = 0;
            while (!parser.EndOfData)
            {
                var fields = parser.ReadFields()?.Select(f => f?.Trim()).ToArray();
                if (fields == null || fields.Length < 5)
                    continue;

                string name = fields[0].ToString();
                string systemName = fields[1].ToString();
                var operatingSystem = await operatingSystemRepository.OperatingSystems.FirstOrDefaultAsync(o => o.Name == systemName);
                if (operatingSystem is null)
                    continue;

                await versionRepository.Add(new ()
                {
                    Name = name,
                    LOperatingSystem = operatingSystem.Id,
                    ReleaseDate = double.TryParse(fields[2], out var rd) ? DateTime.FromOADate(rd) : DateTime.MinValue,
                    CreatedAt = double.TryParse(fields[3], out var dc) ? DateTime.FromOADate(dc) : DateTime.MinValue,
                    UpdatedAt = double.TryParse(fields[4], out var dm) ? DateTime.FromOADate(dm) : DateTime.MinValue,
                    IsDeleted = string.Equals(fields[5], "Yes", StringComparison.OrdinalIgnoreCase),
                });
                counter++;

            }
            return new Response<IEnumerable<VersionSM>>()
            {
                Succeeded = counter > 0,
                Message = $"Successfully imported {counter} versions"
            };
        }
    }
}
