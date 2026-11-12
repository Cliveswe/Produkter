using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Produkter.Data;
using Produkter.Models;

namespace Produkter;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("Starting application...");

        // Load environment variables
        // Locate and load .env
        var envPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            ".env"
            );

        Console.WriteLine($"Looking for: {envPath}");

        if (!File.Exists(envPath))
        {
            Console.WriteLine(".env file not found!");
            return;
        }

        Env.Load(envPath);
        Console.WriteLine("\nChecking loaded variables:");

        Console.WriteLine($"DB_HOST: {Environment.GetEnvironmentVariable("DB_HOST") ?? "NOT FOUND"}");
        Console.WriteLine($"DB_PORT: {Environment.GetEnvironmentVariable("DB_PORT") ?? "NOT FOUND"}");
        Console.WriteLine($"DB_NAME: {Environment.GetEnvironmentVariable("DB_NAME") ?? "NOT FOUND"}");
        Console.WriteLine($"DB_USER: {Environment.GetEnvironmentVariable("DB_USER") ?? "NOT FOUND"}");
        Console.WriteLine($"DB_PASSWORD loaded: {!string.IsNullOrEmpty(Environment.GetEnvironmentVariable("DB_PASSWORD"))}");

        // Read database settings
        var host = Environment.GetEnvironmentVariable("DB_HOST");
        var port = Environment.GetEnvironmentVariable("DB_PORT");
        var database = Environment.GetEnvironmentVariable("DB_NAME");
        var username = Environment.GetEnvironmentVariable("DB_USER");
        var password = Environment.GetEnvironmentVariable("DB_PASSWORD");

        // Validate environment variables
        if (string.IsNullOrWhiteSpace(host) ||
            string.IsNullOrWhiteSpace(port) ||
            string.IsNullOrWhiteSpace(database) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Missing database environment variables!");
            return;
        }

        Console.WriteLine($"Host: {host}");
        Console.WriteLine($"Port: {port}");
        Console.WriteLine($"Database: {database}");
        Console.WriteLine($"Username: {username}");
        Console.WriteLine("Password loaded: Yes");

        // Build connection string
        var connectionString =
            $"Host={host};" +
            $"Port={port};" +
            $"Database={database};" +
            $"Username={username};" +
            $"Password={password}";

        // Configure EF Core
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        await using AppDbContext db = new AppDbContext(options);

        // Test connection
        try
        {
            Console.WriteLine("\nAttempting database connection...");

            await db.Database.OpenConnectionAsync();

            Console.WriteLine("Successfully connected to PostgreSQL!");

            await db.Database.CloseConnectionAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine("\nDatabase connection failed!");
            Console.WriteLine(ex.ToString());
        }
        List<Kund> kunder = await db.Kunder.ToListAsync();
        Console.WriteLine(kunder.Count);
        //foreach (var kund in kunder)
        //{
        //    Console.WriteLine(
        //        $"{kund.KundId}: {kund.Fornamn} {kund.Efternamn} - {kund.Epost}"
        //    );
        //}
    }
}