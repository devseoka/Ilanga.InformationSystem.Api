using Ilanga.InformationSystem.Domain.Contracts.Repository;
using Ilanga.InformationSystem.Infrastructure.Data.Context;

namespace Ilanga.InformationSystem.Infrastructure.Data.Repositories
{
    internal class UserRepository(IlangaDataContext context) : IUserRepository
    {
        private readonly IlangaDataContext _context = context;
        public IQueryable<User> Users => _context.Users;

        public async Task<IEnumerable<User>> Get()
        {
            return await Users.ToListAsync();
        }

        public async Task<IEnumerable<User>> Get(int page, int size)
        {
            return await Users
                .Distinct()
                .OrderBy(x => x.Id)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync();
        }

        public async Task<User> Get(string id)
        {
            return await Users.FirstOrDefaultAsync(x => x.Id == id);
        }
        public async Task<User> Find(string username)
        {
            return await Users.FirstOrDefaultAsync(x => x.Name == username);
        }
    }
}
