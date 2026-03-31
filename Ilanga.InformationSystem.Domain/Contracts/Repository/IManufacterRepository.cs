using Ilanga.InformationSystem.Domain.Models;

namespace Ilanga.InformationSystem.Domain.Contracts.Repository
{
    public interface IManufacterRepository
    {
        IQueryable<Manufacture> Manufactures { get; }
        Task<Manufacture> Add(Manufacture manufacture);
        Task<Manufacture> Delete(Manufacture manufacture);

    }
}
