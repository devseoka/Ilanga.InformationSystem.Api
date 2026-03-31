using Ilanga.InformationSystem.Domain.Contracts.Repository;
using Ilanga.InformationSystem.Infrastructure.Data.Context;

namespace Ilanga.InformationSystem.Infrastructure.Data.Repositories
{
    public class ManufactureRepository(IlangaDataContext context) : IManufacterRepository
    {
        public IQueryable<Manufacture> Manufactures => context.Manufactures;

        public async Task<Manufacture> Add(Manufacture manufacture)
        {
            var entry = context.Manufactures.Add(manufacture);
            await context.SaveChangesAsync();
            return entry.Entity;
        }

        public async Task<Manufacture> Delete(Manufacture manufacture)
        {
            var entry = context.Manufactures.Remove(manufacture);
            await context.SaveChangesAsync();
            return entry.Entity;
        }
    }
}
