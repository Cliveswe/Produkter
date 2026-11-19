using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Produkter.Data;
using Produkter.Services;

namespace Produkter.Extensions;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the application's PostgreSQL database context and core services.
    /// </summary>
    /// <remarks>Configures Entity Framework Core to use PostgreSQL with debug logging for executed SQL and
    /// transaction events, and registers the scoped application services used by the application.</remarks>
    /// <param name="services">The service collection to which the database context and application services are added.</param>
    /// <param name="connectionString">The PostgreSQL connection string used to configure the application database context.</param>
    /// <returns>The same service collection so additional service registrations can be chained.</returns>
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        string connectionString)
    {

        services.AddSingleton<QueryCounterInterceptor>();

        // AddDbContextFactory lets us create a fresh context for each measurement without
        // changing our existing service architecture.
        _ = services.AddDbContextFactory<AppDbContext>((serviceProvider, options) =>
        {
            options.UseNpgsql(connectionString);
            options.AddInterceptors(
                serviceProvider.GetRequiredService<QueryCounterInterceptor>());
            options.LogTo(
                Console.WriteLine,
                new[]
                {
                    RelationalEventId.CommandExecuted,
                    RelationalEventId.TransactionStarted,
                    RelationalEventId.TransactionCommitted,
                    RelationalEventId.TransactionRolledBack
                },
                LogLevel.Debug);
        });

        // Register application services
        services.AddScoped<ProduktService>();
        services.AddScoped<BestallningService>();
        services.AddScoped<TestService>();

        return services;
    }

   
}