using Ilanga.InformationSystem.Application.ServiceModels;
using Ilanga.InformationSystem.Application.ServiceModels.Response;
using Ilanga.InformationSystem.Domain.Contracts;
using Ilanga.InformationSystem.Domain.Contracts.Repository;
using Ilanga.InformationSystem.Domain.Contracts.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.FileIO;
using OS = Ilanga.InformationSystem.Domain.Models.OperatingSystem;

namespace Ilanga.InformationSystem.Application.Services
{
    public class OperatingSystemService(IOSRepository osRepository) : IOperatingSystemService
    {
        IQueryable<OperatingSystemSM> OperatingSystems => osRepository
            .OperatingSystems.Select(x => new OperatingSystemSM
            {
                DateCreated = x.CreatedAt,
                Description = x.Description,
                Name = x.Name,
                IsDeleted = x.IsDeleted,
                Id = x.Id,
                LastUpdated = x.UpdatedAt,
                LastUpdatedBy = x.LUserUpdate
            });

        public async Task<IResponse> Delete(string id)
        {
            var operatingSystem = await osRepository.OperatingSystems.FirstOrDefaultAsync(x => x.Id == id);
            if (operatingSystem is null)
                return new Response<IList<string>>
                {
                    Succeeded = false,
                    Value = ["Selected operating system does not exists."]
                };
            await osRepository.Delete(operatingSystem);
            return new Response<OperatingSystem>
            {
                Succeeded = true,
                Message = @$"{operatingSystem.Name} was sucessfully deleted."
            };
        }

        public async Task<IResponse> FindByIdAsync(string id)
        {
            var operatingSystem = await OperatingSystems.FirstOrDefaultAsync(x => x.Id == id);
            if (operatingSystem is null)
                return new Response<IList<string>> 
                {
                    Succeeded = false, 
                    Value = ["Selected operating system does not exists."]
                };
            return new Response<OperatingSystemSM>
            {
                Succeeded = true,
                Value = operatingSystem
            };
        }

        public async Task<IResponse> GetOperatingSystem()
        {
            var operatingSystems = await OperatingSystems.ToListAsync();
            return new Response<IList<OperatingSystemSM>>
            {
                Succeeded = true,
                Value = operatingSystems
            };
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
                var operatingSystem = await OperatingSystems.FirstOrDefaultAsync(x => x.Name == name);
                if (operatingSystem is not null)
                    continue;

                await osRepository.Add(new OS
                {
                    Name = name,
                    Description = fields[1].ToString(),
                    CreatedAt = double.TryParse(fields[2], out var dc) ? DateTime.FromOADate(dc) : DateTime.MinValue,
                    UpdatedAt = double.TryParse(fields[3], out var dm) ? DateTime.FromOADate(dm) : DateTime.MinValue,
                    IsDeleted = string.Equals(fields[4], "Yes", StringComparison.OrdinalIgnoreCase),
                });
                counter++;
            }
            return new Response<IEnumerable<OperatingSystemSM>>()
            {
                Succeeded = counter > 0,
                Message = $"Successfully imported {counter} manufactures."
            };
        }
    }
}
