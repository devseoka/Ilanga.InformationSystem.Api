using Ilanga.InformationSystem.Domain.Contracts.Repository;
using Ilanga.InformationSystem.Domain.Enums;
using Ilanga.InformationSystem.Domain.Models;
using Ilanga.InformationSystem.Domain.Settings;
using Ilanga.InformationSystem.Infrastructure.Data.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Ilanga.InformationSystem.Api.Extensions
{
    /// <summary>
    /// Provides extension methods for <see cref="IServiceProvider"/> to seed default users and roles.
    /// </summary>
    public static class ServiceProviderExtensions
    {
        /// <summary>
        /// Ensures that a base administrator user exists at application startup.
        /// If the user does not exist, it creates the user and assigns all roles defined in <see cref="ERole"/>.
        /// </summary>
        /// <param name="serviceProvider">The application's service provider.</param>
        /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown if the base user creation or role assignment fails. The exception message
        /// includes all <see cref="IdentityError"/> descriptions returned by <see cref="UserManager{TUser}"/>.
        /// </exception>
        public static async Task ConfigureBaseAdministratorAsync(this IServiceProvider serviceProvider) {
            using var scope = serviceProvider.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

            var options =  scope.ServiceProvider.GetRequiredService<IOptionsMonitor<AdministratorSettings>>();
            ArgumentNullException.ThrowIfNull(options);

            var user = await userManager.FindByNameAsync(options.CurrentValue.UserName);
          if (user is not null)
                return;
            var manufactureRepository = scope.ServiceProvider.GetRequiredService<IManufacterRepository>();
            var manufacture = await manufactureRepository.Manufactures.FirstOrDefaultAsync(x => x.Name == options.CurrentValue.Organization);
            manufacture ??= await manufactureRepository.Add(new Manufacture
                {
                    Name = options.CurrentValue.Organization,
                    RegistrationNumber = options.CurrentValue.RegNumber
                });
          

            user = new User
            {
                Name = options.CurrentValue.Name,
                Email = options.CurrentValue.UserName,
                UserName = options.CurrentValue.UserName,
                Id = Guid.NewGuid().ToString(),
                LTenant = manufacture.Id
            };
               

            var response = await userManager.CreateAsync(user, options.CurrentValue.Password);
            if (!response.Succeeded) 
                throw new InvalidOperationException($@"Failed to populate base user at startup. 
                      Errors:{Environment.NewLine}{string.Join(Environment.NewLine, response.Errors.Select(e => e.Description))}");
            response = await userManager.AddToRoleAsync(user, nameof(ERole.Super));
             if (!response.Succeeded)
                throw new InvalidOperationException($@"Failed to assign super user administrative rights. 
                      Errors:{Environment.NewLine}{string.Join(Environment.NewLine, response.Errors.Select(e => e.Description))}");
        }
        /// <summary>
        /// Ensures that the database is created and up to date by applying all pending
        /// Entity Framework Core migrations with retry support.
        /// </summary>
        /// <remarks>
        /// This method creates a scoped service provider, resolves the
        /// <see cref="IlangaDataContext"/>, and executes <c>Database.MigrateAsync()</c>.
        /// 
        /// A retry mechanism is used to handle transient failures commonly encountered
        /// during application startup in containerized or cloud environments
        /// (e.g., SQL Server not yet available).
        /// 
        /// <para>
        /// <strong>Intended usage:</strong>
        /// </para>
        /// <list type="bullet">
        ///   <item>Local development environments</item>
        ///   <item>Docker-based single-instance deployments</item>
        ///   <item>Integration and CI testing</item>
        /// </list>
        /// 
        /// <para>
        /// <strong>Production caution:</strong>
        /// </para>
        /// This method should <strong>not</strong> be executed during application startup
        /// in horizontally scaled or multi-instance production environments, as concurrent
        /// migration attempts may cause schema locks or startup failures.
        /// 
        /// In production, database migrations should be executed as a separate deployment
        /// step (e.g., migration container, CI/CD pipeline, or Kubernetes job).
        /// </remarks>
        /// <exception cref="Exception">
        /// Thrown when all retry attempts to apply migrations fail.
        /// </exception>
        /// <returns>
        /// A task that completes when the database migrations have been successfully
        /// applied or fails after exhausting all retry attempts.
        /// </returns>
        public static async Task EnsureDatabaseCreateAsync(this IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<IlangaDataContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<IlangaDataContext>>();
            




            const int maxRetries = 10;
            var delay = TimeSpan.FromSeconds(5);

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    logger.LogInformation("Running database migrations (Attempt {Attempt}/{MaxRetries}), {ConnectionString}",attempt, maxRetries);
                    await context.Database.MigrateAsync();
                    logger.LogInformation("Database migrations completed successfully at {DateCompleted}", DateTimeOffset.UtcNow.DateTime);
                    return;
                }
                catch (Exception ex)
                {
                    logger.LogWarning(
                        ex,
                        "Database migration attempt {Attempt}/{MaxRetries} failed",
                        attempt, maxRetries);

                    if (attempt == maxRetries)
                        throw;

                    await Task.Delay(delay);
                }
            }
        }

    }
}
