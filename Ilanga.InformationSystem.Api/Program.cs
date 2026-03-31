using Ilanga.InformationSystem.Api.Extensions;
using Ilanga.InformationSystem.Api.Middleware;
using Ilanga.InformationSystem.Domain.Settings;
using Ilanga.InformationSystem.Application;
using Serilog;
using System.Reflection;
using System.Text;
using Serilog.Events;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.AspNetCore.Authorization;

try
{

    Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateBootstrapLogger();

    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddSerilog();
    builder.Services.ConfigureApiOptions(builder.Configuration);
    var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>()!;


    builder.Services.AddHttpContextAccessor();

    var connectionString = builder.Configuration.GetConnectionString("Ilanga");
    ArgumentException.ThrowIfNullOrEmpty(connectionString);
    builder.Services.ConfigureDatabases(connectionString);

    builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());
    builder.Services.ConfigureServices();

    builder.Services.ConfigureIdentity();
    builder.Services.ConfigureAuth(jwtSettings);

    // Add services to the container.
    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.ConfigureEndpoints();
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(config =>
    {
        config.SwaggerDoc("v1", new() { Title = "Ilanga Information Systems Web Api", Version = "v1" });
    });

    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    var app = builder.Build();

    app.UseSerilogRequestLogging();

    app.UseExceptionHandler();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseAuthentication();
    app.UseAuthorization();

    app.UseHttpsRedirection();

    app.MapControllers();

    await app.Services.EnsureDatabaseCreateAsync();
    await app.Services.ConfigureBaseAdministratorAsync();

    await app.RunAsync();


}
catch (Exception exception) when (exception is not HostAbortedException)
{
    var @string = new StringBuilder();
    @string.Append(exception);
    Log.Error(exception, @string.ToString());
}
finally
{
    await Log.CloseAndFlushAsync();
}