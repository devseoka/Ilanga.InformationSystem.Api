using Ilanga.InformationSystem.Domain.Models;

namespace Ilanga.InformationSystem.Domain.Contracts.Repository
{
    public interface IUserRepository
    {
        IQueryable<User> Users { get; }
        Task<IEnumerable<User>> Get();
        Task<IEnumerable<User>> Get(int page, int size);
        Task<User> Get(string id);
        Task<User> Find(string username);
    }
}
