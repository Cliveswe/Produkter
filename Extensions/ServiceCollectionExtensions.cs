using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Produkter.Data;
using Produkter.Services;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace Produkter.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(connectionString);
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
        services.AddScoped<KundService>();
        services.AddScoped<ProduktService>();
        services.AddScoped<BestallningService>();
        services.AddScoped<TestService>();

        return services;
    }
}
