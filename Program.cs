using DotNetEnv;
using FluentNHibernate.Cfg.Db;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Produkter.Data;
using Produkter.Models;
using Produkter.Services;
using System.Data.Common;

namespace Produkter;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("Starting application...");

        // Load environment variables
        if (!LoadEnvironmentVariables())
        {
            return;
        }

        string? host = Environment.GetEnvironmentVariable("DB_HOST");
        string? port = Environment.GetEnvironmentVariable("DB_PORT");
        string? database = Environment.GetEnvironmentVariable("DB_NAME");
        string? username = Environment.GetEnvironmentVariable("DB_USER");
        string? password = Environment.GetEnvironmentVariable("DB_PASSWORD");

        if (string.IsNullOrWhiteSpace(host) ||
            string.IsNullOrWhiteSpace(database) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Missing required database environment variables!");
            return;
        }

        int dbPort = string.IsNullOrWhiteSpace(port) ? 5432 : int.Parse(port);

        // Build connection string
        NpgsqlConnectionStringBuilder connectionString = new NpgsqlConnectionStringBuilder
        {
            Host = host,
            Port = dbPort,
            Database = database,
            Username = username,
            Password = password
        };

        // Configure dependency injection
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

        // One DbContext instance per scope
        builder.Services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(connectionString.ConnectionString);
            options.LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);
        });

        // One service instance per scope
        builder.Services.AddScoped<KundService>();

        // Build the application
        using IHost app = builder.Build();

        // request KundService, DI automatically creates its AppDbContext dependency.
        // Create a scope and resolve the service
        await using var scope = app.Services.CreateAsyncScope();

        KundService kundService =
            scope.ServiceProvider.GetRequiredService<KundService>();

        // Execute database operations
        await kundService.GetAllKunderAsync();

    }

    private static bool ValidateEnvironmentVariables(string? host, string? port, string? database, string? username, string? password)
    {
        if (string.IsNullOrWhiteSpace(host) ||
            string.IsNullOrWhiteSpace(port) ||
            string.IsNullOrWhiteSpace(database) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Missing database environment variables!");
            return false;
        }

        return true;
    }


    private static bool LoadEnvironmentVariables()
    {
        // Locate and load .env
        string envPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            ".env"
            );

        Console.WriteLine($"Looking for: {envPath}");

        if (!File.Exists(envPath))
        {
            Console.WriteLine(".env file not found!");
            return false;
        }

        Env.Load(envPath);
        Console.WriteLine("\nChecking loaded variables:");

        Console.WriteLine($"DB_HOST: {Environment.GetEnvironmentVariable("DB_HOST") ?? "NOT FOUND"}");
        Console.WriteLine($"DB_PORT: {Environment.GetEnvironmentVariable("DB_PORT") ?? "NOT FOUND"}");
        Console.WriteLine($"DB_NAME: {Environment.GetEnvironmentVariable("DB_NAME") ?? "NOT FOUND"}");
        Console.WriteLine($"DB_USER: {Environment.GetEnvironmentVariable("DB_USER") ?? "NOT FOUND"}");
        Console.WriteLine($"DB_PASSWORD loaded: {!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DB_PASSWORD"))}");

        return true;
    }
}