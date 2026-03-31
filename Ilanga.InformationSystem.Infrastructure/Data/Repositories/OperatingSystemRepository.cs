using Ilanga.InformationSystem.Domain.Contracts.Repository;
using Ilanga.InformationSystem.Infrastructure.Data.Context;
using OperatingSystem = Ilanga.InformationSystem.Domain.Models.OperatingSystem;
namespace Ilanga.InformationSystem.Infrastructure.Data.Repositories
{
    public class OperatingSystemRepository(IlangaDataContext context) : IOSRepository
    {
        public IQueryable<OperatingSystem> OperatingSystems => context.OperatingSystems;

        public async Task<OperatingSystem> Add(OperatingSystem operatingSystem)
        {
            var entry = context.OperatingSystems.Add(operatingSystem);
            await context.SaveChangesAsync();
            return entry.Entity;
        }

        public async Task Add(IEnumerable<OperatingSystem> operatingSystems)
        {
            context.OperatingSystems.AddRange(operatingSystems);
            await context.SaveChangesAsync();
        }

        public async Task<OperatingSystem> Delete(OperatingSystem operatingSystem)
        {
            var entry = context.OperatingSystems.Remove(operatingSystem);
            await context.SaveChangesAsync();
            return entry.Entity;
        }

        public async Task<OperatingSystem> Update(OperatingSystem operatingSystem)
        {
            var entry =  context.OperatingSystems.Update(operatingSystem);
            await context.SaveChangesAsync();
            return entry.Entity;
        }
    }
}
