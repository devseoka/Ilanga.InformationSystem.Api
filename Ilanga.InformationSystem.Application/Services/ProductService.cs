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
    public class ProductService(
        IProductRepository productRepository, 
        IManufacterRepository manufacterRepository,
        IOSRepository osRepository) : IProductService
    {
        private readonly IQueryable<ProductSM> Products = productRepository.Products.Select(x => new ProductSM()
        {
            Id = x.Id,
            Name = x.Name,
            DateCreated = x.CreatedAt,
            IsDeleted = x.IsDeleted,
            LastUpdated = x.UpdatedAt,
            LastUpdatedBy = x.LUserUpdate,
            TenantId = x.LTenant
        });
        public async Task<IResponse> DeleteAsync(string id)
        {
            var product = await productRepository.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (product == null)
                return new Response<string[]> { Value = ["Selected product does not exists"], Succeeded = false };
            _ = await productRepository.Delete(product);
            return new Response<ProductSM> { Message = $@"{product.Name} was successfully deleted", Succeeded = true };
        }

        public async Task<IResponse> FindProductByIdAsync(string id)
        {
            var product = await Products.FirstOrDefaultAsync(x => x.Id == id);
            if (product == null)
                return new Response<string[]> { Value = ["Selected product does not exists"], Succeeded = false };
            return new Response<ProductSM> { Succeeded = true, Value = product };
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
                if (fields == null || fields.Length < 7)
                    continue;

                var manufactureName = fields[0].Trim();
                var manufacturer = await manufacterRepository.Manufactures.FirstOrDefaultAsync(x => x.Name == manufactureName);
                if (manufacturer is null)
                    continue;
                var systemName = fields[2].Trim();
                var system = await osRepository.OperatingSystems.FirstOrDefaultAsync(x => x.Name == systemName);
                if(system is null)
                    continue;


                await productRepository.Add(new Product
                {
                    Name = fields[1].Trim(),
                    LTenant = manufacturer.Id,
                    LOperatingSystem = system.Id,
                    ReleaseDate = double.TryParse(fields[3], out var rd) ? DateTime.FromOADate(rd) : DateTime.MinValue,
                    CreatedAt = double.TryParse(fields[4], out var dc) ? DateTime.FromOADate(dc) : DateTime.MinValue,
                    UpdatedAt = double.TryParse(fields[5], out var dm) ? DateTime.FromOADate(dm) : DateTime.MinValue,
                    IsDeleted = string.Equals(fields[6], "Yes", StringComparison.OrdinalIgnoreCase)
                });

                counter++;
            }
            return new Response<IEnumerable<OperatingSystemSM>>()
            {
                Succeeded = counter > 0,
                Message = $"Successfully imported {counter} products/catalogs."
            };
        }
    }
}
