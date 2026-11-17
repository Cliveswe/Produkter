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
        services.AddScoped<KundService>();
        services.AddScoped<ProduktService>();
        services.AddScoped<BestallningService>();
        services.AddScoped<TestService>();

        return services;
    }

    /// <summary>
    /// Writes the title between separator lines, preceded by a blank line.
    /// </summary>
    /// <param name="title">The section title to write.</param>
    public static void WriteSection(this string title)
    {
        Console.WriteLine();
        Console.WriteLine("========================================");
        Console.WriteLine($"  {title}");
        Console.WriteLine("========================================");
    }

    /// <summary>
    /// Writes the message in green.
    /// </summary>
    /// <param name="message">The message to write.</param>
    public static void WriteSuccess(this string message)
    {
        WriteColoredMessage(message, ConsoleColor.Green);
    }

    /// <summary>
    /// Writes a warning message in yellow.
    /// </summary>
    /// <param name="message">The warning message to write.</param>
    public static void WriteWarning(this string message)
    {
        WriteColoredMessage(message, ConsoleColor.Yellow);
    }

    /// <summary>
    /// Writes the message to the console in red.
    /// </summary>
    /// <param name="message">The message to write.</param>
    public static void WriteError(this string message)
    {
        WriteColoredMessage(message, ConsoleColor.Red);
    }

    /// <summary>
    /// Writes the specified message to the console in cyan.
    /// </summary>
    /// <param name="message">The message to write.</param>
    public static void WriteInfo(this string message)
    {
        WriteColoredMessage(message, ConsoleColor.Cyan);
    }

    /// <summary>
    /// Writes a message to the console in the specified foreground color, then restores the original color.
    /// </summary>
    /// <param name="message">The message to write.</param>
    /// <param name="color">The foreground color to use while writing the message.</param>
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