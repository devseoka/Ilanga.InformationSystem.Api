using Ilanga.InformationSystem.Application.ServiceModels;
using Ilanga.InformationSystem.Application.ServiceModels.Response;
using Ilanga.InformationSystem.Domain.Contracts;
using Ilanga.InformationSystem.Domain.Contracts.Repository;
using Ilanga.InformationSystem.Domain.Contracts.Services;
using Ilanga.InformationSystem.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic.FileIO;

namespace Ilanga.InformationSystem.Application.Services
{
    public class ManufactureService(IManufacterRepository manufacterRepository) : IManufactureService
    {
        private readonly IQueryable<ManufactureSM> Manufactures = manufacterRepository.Manufactures.Select(m => new ManufactureSM
        {
           Id = m.Id,
           DateCreated = m.CreatedAt,
           LastUpdated = m.UpdatedAt,
           NoEmployee = m.NumberOfEmployees,
           RegNumber = m.RegistrationNumber,
           LastUpdatedBy = m.LUserUpdate,
           Name = m.Name
        });

        public async Task<IResponse> Delete(string id)
        {
            var manufacture =  await manufacterRepository.Manufactures.SingleOrDefaultAsync(x => x.Id == id);
            if (manufacture is null)
                return new Response<IEnumerable<string>> 
                { Value = ["Selected manufacturer does not exists."], Succeeded = false };
            await manufacterRepository.Delete(manufacture);
            return new Response<ManufactureSM> { 
                Succeeded = true, 
                Message = $"Successfully delete {manufacture.Name} manufacture" };
        }

        public async Task<IResponse> GetManufactureById(string id)
        {
            var manufacture = await Manufactures.FirstOrDefaultAsync(m => m.Id == id);
            if (manufacture is null)
                return new Response<IEnumerable<string>> { Value = ["Selected manufacture does not exists"], Succeeded = false };
            return new Response<ManufactureSM> { Value = manufacture, Succeeded = true };
        }

        public async Task<IResponse> GetManufactures()
        {
            var manufactures = await Manufactures.ToListAsync();
            if (manufactures.Count == 0)
                return new Response<IEnumerable<string>> { Value = ["Manufactures are yet to be added to our application"], Succeeded = false };
            return new Response<List<ManufactureSM>> { Value = manufactures, Succeeded = true };
        }

        public async Task<IResponse> GetManufactures(int page, int size)
        {
            var manufactures = await Manufactures
                .Distinct()
                .OrderBy(x => x.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();
            if (manufactures.Count == 0)
                return new Response<IEnumerable<string>> { Value = ["Manufactures are yet to be added to our application"], Succeeded = false };
            return new Response<List<ManufactureSM>> { Value = manufactures, Succeeded = true };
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

                string name = fields[0].Trim().ToString();
                var manufacture = await Manufactures.FirstOrDefaultAsync(x => x.Name.Trim() == name);
                if (manufacture is not null)
                    continue;

               await manufacterRepository.Add(new Manufacture
                {
                    Name = name,
                    NumberOfEmployees = Convert.ToInt32(fields[1]),
                    RegistrationNumber = fields[2],
                    CreatedAt = double.TryParse(fields[3], out var dc) ? DateTime.FromOADate(dc) : DateTime.MinValue,
                    UpdatedAt = double.TryParse(fields[4], out var dm) ? DateTime.FromOADate(dm) : DateTime.MinValue,
                    IsDeleted = string.Equals(fields[5], "Yes", StringComparison.OrdinalIgnoreCase),
               });
                counter++;
            }

            return new Response<IEnumerable<VersionSM>>()
            {
                Succeeded = counter > 0,
                Message = $"Successfully imported {counter} manufactures"
            };
        }
    }
}
