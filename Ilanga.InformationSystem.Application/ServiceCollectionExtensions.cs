using Ilanga.InformationSystem.Application.Services;
using Ilanga.InformationSystem.Domain.Contracts.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Ilanga.InformationSystem.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection ConfigureServices(this IServiceCollection services)
    {
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IManufactureService, ManufactureService>();
        services.AddScoped<IOperatingSystemService, OperatingSystemService>();
        services.AddScoped<IVersionService, VersionService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IPasswordService, PasswordService>();
        return services;
    }
}
