
using Ilanga.InformationSystem.Domain.Contracts;
using System.Security.Claims;

namespace Ilanga.InformationSystem.Infrastructure.Data
{
    public class IlangaSaveChangeInterceporAsync(IHttpContextAccessor httpContextAccessor) : SaveChangesInterceptor
    {
        private readonly IHttpContextAccessor _httpContextAccessor = httpContextAccessor;
        private ClaimsPrincipal User => _httpContextAccessor.HttpContext?.User;
        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(eventData);
            if (eventData.Context is null) return result;
            var id = User?.FindFirstValue(ClaimTypes.NameIdentifier);
            Update(eventData.Context, id);
            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private static void Update(DbContext context, string id)
        {
            if (context is null) return;
            var entries = context.ChangeTracker.Entries<IDataModel>();
            foreach (var entry in entries)
            {
                entry.Entity.LUserUpdate = id;
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.CreatedAt = DateTimeOffset.UtcNow;
                        entry.Entity.UpdatedAt = DateTimeOffset.UtcNow;
                        break;

                    case EntityState.Modified:
                        entry.Entity.UpdatedAt = DateTimeOffset.UtcNow;
                        entry.Entity.SeqNumber++;
                        entry.Entity.LUserUpdate = id;
                        entry.Entity.IsDeleted = false;
                        break;

                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.Entity.SeqNumber++;
                        entry.Entity.UpdatedAt = entry.Property(nameof(IDataModel.UpdatedAt)).OriginalValue as DateTimeOffset? ?? default;
                        entry.Entity.DeletedAt = DateTimeOffset.UtcNow;
                        entry.Entity.LUserUpdate = id;
                        entry.Entity.IsDeleted = true;
                        break;
                }

            }
        }
    }
}
