namespace Ilanga.InformationSystem.Domain.Contracts
{
    public interface IUserContext
    {
        string TenantId { get; }
        IEnumerable<string> Roles { get; }
        bool IsAuthenticated { get; }
        bool IsTenant { get; }
    }
}
