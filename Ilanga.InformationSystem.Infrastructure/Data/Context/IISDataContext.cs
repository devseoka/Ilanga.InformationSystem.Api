using Ilanga.InformationSystem.Domain.Contracts;
using OperatingSystem = Ilanga.InformationSystem.Domain.Models.OperatingSystem;
using Version = Ilanga.InformationSystem.Domain.Models.Version;

namespace Ilanga.InformationSystem.Infrastructure.Data.Context
{
    public class IlangaDataContext(DbContextOptions<IlangaDataContext> options, IUserContext userContext) : IdentityDbContext<User,
        Role, string, UserClaim, UserRole, UserLogin, RoleClaim, UserToken>(options)
    {
        public string TenantId => userContext.TenantId;

        public bool IsSuper => 
            userContext.IsAuthenticated &&
            userContext.Roles.Any(role => role.Equals(nameof(ERole.Super), StringComparison.OrdinalIgnoreCase));
        public bool IsAuthenticated => userContext.IsAuthenticated;
        public DbSet<Manufacture> Manufactures { get; init; }
        public DbSet<OperatingSystem> OperatingSystems { get; init; }
        public DbSet<Version> Versions { get; init; }
        public DbSet<Product> Catalogs { get; init; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.ConfigureRelations();
            builder.HasTenantAndSoftDeleteQueryFilter(this);
        }
    }
}
