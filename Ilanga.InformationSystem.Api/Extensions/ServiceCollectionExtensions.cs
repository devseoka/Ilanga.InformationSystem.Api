using Ilanga.InformationSystem.Domain.Models;
using Ilanga.InformationSystem.Domain.Settings;
using Ilanga.InformationSystem.Infrastructure.Data.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Security.Claims;
using System.Text;

namespace Ilanga.InformationSystem.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection ConfigureAuth(this IServiceCollection services, JwtSettings settings)
        {
            var bytes = Encoding.UTF8.GetBytes(settings.SecretKey);

            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(cfg =>
                {
                    cfg.RequireHttpsMetadata = false;
                    cfg.SaveToken = true;
                    cfg.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = false,
                        ValidateAudience = false,
                        ValidAudiences = settings.Audiences,
                        ValidIssuer = settings.Issuer,
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(bytes),
                        ClockSkew = TimeSpan.Zero
                    };

                    cfg.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            Log.Error(context.Exception, "Authentication failed. Error: {Message}", context.Exception.Message);
                            return Task.CompletedTask;
                        },
                        OnChallenge = context =>
                        {
                            Log.Warning("Auth Challenge: User is unauthorized for {Path}", context.Request.Path);
                            return Task.CompletedTask;
                        },
                        OnTokenValidated = (context) =>
                        {
                            return Task.CompletedTask;
                        }
                    };
                });

            return services;
        }

        public static IServiceCollection ConfigureEndpoints(this IServiceCollection services)
        {
            services.AddControllers((configure) =>
            {
                var policy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
                configure.Filters.Add(new AuthorizeFilter(policy));
            });
            return services;
        }
       
        public static IServiceCollection ConfigureIdentity(this IServiceCollection services)
        {
            services
                .AddIdentity<User, Role>((options) =>
                {
                    options.Password.RequireDigit = true;
                    options.Password.RequireLowercase = true;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequiredLength = 8;

                    options.User.RequireUniqueEmail = true;
                    options.ClaimsIdentity.UserIdClaimType = ClaimTypes.NameIdentifier;
                    options.ClaimsIdentity.UserNameClaimType = ClaimTypes.Name;
                })
                .AddEntityFrameworkStores<IlangaDataContext>()
                .AddDefaultTokenProviders();
            return services;
        }
        public static IServiceCollection ConfigureApiOptions(this IServiceCollection services, IConfiguration configuration) {

            services.AddOptions<JwtSettings>()
                .Bind(configuration.GetSection("Jwt"))
                .ValidateDataAnnotations()
                .ValidateOnStart();
            services.AddOptions<AdministratorSettings>()
                .Bind(configuration.GetSection("Administrator"))
                .ValidateDataAnnotations()
                .ValidateOnStart();
            return services;
        }
    }
}
