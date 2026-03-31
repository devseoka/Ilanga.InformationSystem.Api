using Ilanga.InformationSystem.Domain.Contracts.Repository;
using Ilanga.InformationSystem.Infrastructure.Data.Context;
using Version = Ilanga.InformationSystem.Domain.Models.Version;

namespace Ilanga.InformationSystem.Infrastructure.Data.Repositories
{
    public class VersionRepository(IlangaDataContext context) : IVersionRepository
    {
        public IQueryable<Version> Versions => context.Versions;

        public async Task<Version> Add(Version version)
        {
            var entry = context.Versions.Add(version);
            await context.SaveChangesAsync();
            return entry.Entity;
        }

        public async Task<Version> Delete(Version version)
        {
            var entry = context.Versions.Remove(version);
            await context.SaveChangesAsync();
            return entry.Entity;
        }
    }
}
