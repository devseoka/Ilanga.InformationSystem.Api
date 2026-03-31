using Version = Ilanga.InformationSystem.Domain.Models.Version;

namespace Ilanga.InformationSystem.Domain.Contracts.Repository
{
    public interface IVersionRepository
    {
        IQueryable<Version> Versions { get; }
        Task<Version> Add(Version version);
        Task<Version> Delete(Version version);
    }
}
