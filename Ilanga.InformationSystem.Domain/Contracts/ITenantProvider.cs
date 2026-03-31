namespace Ilanga.InformationSystem.Domain.Contracts
{
    public interface ITenantProvider
    {
        string LTenant { get; }
        bool IsResolved { get; }
    }
}
