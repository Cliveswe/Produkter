using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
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


    public static void WriteSection(this string title)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine($"  {title}");
        Console.WriteLine("========================================");
    }

    public static void WriteSuccess(this string message)
    {
        WriteColoredMessage(message, ConsoleColor.Green);
    }

    public static void WriteWarning(this string message)
    {
        WriteColoredMessage(message, ConsoleColor.Yellow);
    }

    public static void WriteError(this string message)
    {
        WriteColoredMessage(message, ConsoleColor.Red);
    }

    public static void WriteInfo(this string message)
    {
        WriteColoredMessage(message, ConsoleColor.Cyan);
    }

    private static void WriteColoredMessage(string message, ConsoleColor color)
    {
        ConsoleColor originalColor = Console.ForegroundColor;

        try
        {
            Console.ForegroundColor = color;
            Console.WriteLine(message);
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
    }
}