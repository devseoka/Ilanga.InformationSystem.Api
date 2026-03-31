namespace Ilanga.InformationSystem.Domain.Contracts.Repository
{
    using OperatingSystem = Ilanga.InformationSystem.Domain.Models.OperatingSystem;
    public interface IOSRepository
    {
        
        IQueryable<OperatingSystem> OperatingSystems { get; }
        Task<OperatingSystem> Add(OperatingSystem operatingSystem);
        Task Add(IEnumerable<OperatingSystem> operatingSystems);
        Task<OperatingSystem> Delete(OperatingSystem operatingSystem);
        Task<OperatingSystem> Update(OperatingSystem operatingSystem);
    }
}
