using Ilanga.InformationSystem.Domain.Contracts;
using Ilanga.InformationSystem.Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using Ilanga.InformationSystem.Infrastructure.Data.Context;

namespace Ilanga.InformationSystem.Infrastructure.Extensions
{
    /// <summary>
    /// Provides extension methods for <see cref="ModelBuilder"/> to configure entity relationships and mappings.
    /// </summary>

    public static class ModelBuilderExtensions
    {
        /// <summary>
        /// Applies all entity configurations for the application's data models,
        /// such as <see cref="ManufacturerConfiguration"/> and <see cref="ProductConfiguration"/>.
        /// This method sets up relationships, constraints, and default values defined in each configuration.
        /// </summary>
        /// <param name="builder">The <see cref="ModelBuilder"/> instance to apply configurations to.</param>
        /// <returns>The same <see cref="ModelBuilder"/> instance with configurations applied, allowing method chaining.</returns>
        public static ModelBuilder ConfigureRelations(this ModelBuilder builder)
        {
            builder.ApplyConfiguration(new ManufacturerConfiguration());
            builder.ApplyConfiguration(new ProductConfiguration());
            builder.ApplyConfiguration(new OperatingSystemConfiguration());
            builder.ApplyConfiguration(new VersionConfiguration());
            builder.ApplyConfiguration(new TransactionConfiguration());
            builder.ApplyConfiguration(new ProductTransactionConfiguration());


            builder.ApplyConfiguration(new UserConfiguration());
            builder.ApplyConfiguration(new UserClaimConfiguration());
            builder.ApplyConfiguration(new UserLoginConfiguration());
            builder.ApplyConfiguration(new UserTokenConfiguration());

            builder.ApplyConfiguration(new RoleConfiguration());
            builder.ApplyConfiguration(new RolePermissionConfiguration());
            builder.ApplyConfiguration(new UserRoleConfiguration());
            return builder;
        }
        /// <summary>
        /// Applies global query filters for multi-tenancy and soft deletion
        /// to all entities implementing <see cref="IDataModel"/> and
        /// <see cref="ITenantModel"/>.
        ///
        /// The filter ensures:
        /// - Soft-deleted records (<c>IsDeleted = true</c>) are excluded
        /// - Data is restricted to the current tenant (<c>LTenant</c>)
        /// - Super users bypass tenant restrictions
        ///
        /// Tenant and role values are read from the <see cref="IlangaDataContext"/>
        /// instance to ensure per-request evaluation and prevent cross-tenant
        /// data leakage caused by EF Core model caching.
        ///
        /// This method must be called from <see cref="DbContext.OnModelCreating(ModelBuilder)"/>.
        /// </summary>
        /// <param name="builder">The EF Core model builder.</param>
        /// <param name="context">
        /// The current <see cref="IlangaDataContext"/> providing tenant and user context.
        /// </param>
        public static void HasTenantAndSoftDeleteQueryFilter(this ModelBuilder builder, IlangaDataContext context)
        {
            foreach (var clrType in builder.Model.GetEntityTypes().Select(x => x.ClrType))
            {
                if (!typeof(IDataModel).IsAssignableFrom(clrType) ||
                    !typeof(ITenantModel).IsAssignableFrom(clrType))
                    continue;

                var filter = BuildFilterExpression(clrType, context);

                builder.Entity(clrType).HasQueryFilter(filter);
            }
        }

        private static LambdaExpression BuildFilterExpression(Type entityType, IlangaDataContext context)
        {
            var e = Expression.Parameter(entityType, "e");

            // !e.IsDeleted
            var isDeleted = Expression.Not(
                Expression.Property(e, nameof(IDataModel.IsDeleted)));

            // context.IsAuthenticated
            var isAuthenticated = Expression.Property(
                Expression.Constant(context),
                nameof(IlangaDataContext.IsAuthenticated));

            // context.IsSuperUser
            var isSuperUser = Expression.Property(
                Expression.Constant(context),
                nameof(IlangaDataContext.IsSuper));

            // e.LTenant == context.TenantId
            var tenantMatch = Expression.Equal(
                Expression.Property(e, nameof(ITenantModel.LTenant)),
                Expression.Property(
                    Expression.Constant(context),
                    nameof(IlangaDataContext.TenantId)));

            // Apply tenant filter ONLY if authenticated
            // !IsAuthenticated || IsSuperUser || TenantMatch
            var tenantCondition = Expression.OrElse(
                Expression.Not(isAuthenticated),
                Expression.OrElse(isSuperUser, tenantMatch));

            // !IsDeleted && tenantCondition
            var body = Expression.AndAlso(isDeleted, tenantCondition);

            return Expression.Lambda(body, e);
        }


    }
}