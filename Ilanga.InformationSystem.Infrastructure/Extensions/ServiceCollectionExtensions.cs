using Ilanga.InformationSystem.Infrastructure.Data;
using Ilanga.InformationSystem.Infrastructure.Data.Context;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Ilanga.InformationSystem.Domain.Contracts.Repository;
using Ilanga.InformationSystem.Infrastructure.Data.Repositories;
using Ilanga.InformationSystem.Domain.Contracts;
using Ilanga.InformationSystem.Infrastructure.Data.Configurations.Providers;

namespace Ilanga.InformationSystem.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection ConfigureDatabases(this IServiceCollection services, string connectionString)
    {
        services.AddScoped<ITenantProvider, TenantProvider>();
        services.AddSingleton<IlangaSaveChangeInterceporAsync>();
        services.AddDbContext<IlangaDataContext>((serviceProvider, cfg) =>
        {
            var saveChangesInterceptor = serviceProvider.GetRequiredService<IlangaSaveChangeInterceporAsync>();
            cfg.UseSqlServer(connectionString)
            .AddInterceptors(saveChangesInterceptor);
        });
        services.ConfigureRepositories();
        return services;
    }
    public static IServiceCollection ConfigureRepositories(this IServiceCollection services)
    {
        services.TryAddScoped<IUserRepository, UserRepository>();
        services.TryAddScoped<IManufacterRepository, ManufactureRepository>();
        services.TryAddScoped<IOSRepository, OperatingSystemRepository>();
        services.TryAddScoped<IVersionRepository, VersionRepository>();
        services.TryAddScoped<IProductRepository, ProductRepository>();
        services.TryAddScoped<IUserContext, UserContext>();
        return services;
    }
}
