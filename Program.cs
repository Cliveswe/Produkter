using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Produkter.Data;
using Produkter.Models;
using Produkter.Services;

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

        // Read database settings
        string? host, port, database, username, password;
        ReadDatabaseSettings(out host, out port, out database, out username, out password);

        // Validate environment variables
        if (!ValidateEnvironmentVariables(host, port, database, username, password))
        {
            return;
        }

        Console.WriteLine($"Host: {host}");
        Console.WriteLine($"Port: {port}");
        Console.WriteLine($"Database: {database}");
        Console.WriteLine($"Username: {username}");
        Console.WriteLine("Password loaded: Yes");

        // Build connection string
        string connectionString =
            $"Host={host};" +
            $"Port={port};" +
            $"Database={database};" +
            $"Username={username};" +
            $"Password={password}";

        // Configure dependency injection
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

        // One DbContext instance per scope
        builder.Services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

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
        //await kundService.GetAllKunderAsync();

        //// Configure EF Core
        //var options = new DbContextOptionsBuilder<AppDbContext>()
        //    .UseNpgsql(connectionString)
        //    .Options;

        //await using AppDbContext db = new AppDbContext(options);

        //// Test connection
        //try
        //{
        //    Console.WriteLine("\nAttempting database connection...");

        //    await db.Database.OpenConnectionAsync();

        //    Console.WriteLine("Successfully connected to PostgreSQL!");

        //    await db.Database.CloseConnectionAsync();
        //}
        //catch (Exception ex)
        //{
        //    Console.WriteLine("\nDatabase connection failed!");
        //    Console.WriteLine(ex.ToString());
        //}
        //List<Kund> kunder = await db.Kunder.ToListAsync();
        //Console.WriteLine(kunder.Count);
        //foreach (var kund in kunder)
        //{
        //    Console.WriteLine(
        //        $"{kund.KundId}: {kund.Fornamn} {kund.Efternamn} - {kund.Epost}"
        //    );
        //}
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

    private static void ReadDatabaseSettings(out string? host, out string? port, out string? database, out string? username, out string? password)
    {
        host = Environment.GetEnvironmentVariable("DB_HOST");
        port = Environment.GetEnvironmentVariable("DB_PORT");
        database = Environment.GetEnvironmentVariable("DB_NAME");
        username = Environment.GetEnvironmentVariable("DB_USER");
        password = Environment.GetEnvironmentVariable("DB_PASSWORD");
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