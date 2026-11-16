using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Produkter.Data;
using Produkter.Services;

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
                Microsoft.Extensions.Logging.LogLevel.Information);
        });

        // Register application services
        services.AddScoped<KundService>();
        services.AddScoped<ProduktService>();
        services.AddScoped<BestallningService>();

        services.AddScoped<TestService>();
        return services;
    }
}
