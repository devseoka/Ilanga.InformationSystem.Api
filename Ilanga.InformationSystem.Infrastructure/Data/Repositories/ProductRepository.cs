using Ilanga.InformationSystem.Domain.Contracts.Repository;
using Ilanga.InformationSystem.Infrastructure.Data.Context;

namespace Ilanga.InformationSystem.Infrastructure.Data.Repositories
{
    public class ProductRepository(IlangaDataContext context) : IProductRepository
    {
        public IQueryable<Product> Products => context.Catalogs;

        public async Task<Product> Add(Product product)
        {
            var entry = context.Catalogs.Add(product);
            await context.SaveChangesAsync();
            return entry.Entity;
        }

        public async Task<Product> Delete(Product product)
        {
            var entry = context.Catalogs.Remove(product);
            await context.SaveChangesAsync();
            return entry.Entity;
        }

        public async Task<Product> FindByIdAsync(string id)
        {
            var product = await context.Catalogs.FindAsync(id);
            return product;
        }
    }
}
