using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Produkter.Configuration;
using Produkter.Extensions;
using Produkter.Services;

namespace Produkter;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("Starting application...");

        // Load environment variables from .env file
        string connectionString = DatabaseConfiguration.GetConnectionString();

        // Configure dependency injection
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

        // Add application services and configure the database context
        builder.Services.AddApplicationServices(connectionString);

        // Build the application
        using IHost app = builder.Build();

        // request KundService, DI automatically creates its AppDbContext dependency.
        // Create a scope and resolve the service
        await using var scope = app.Services.CreateAsyncScope();

        // Resolve the TestService and run all tests
        TestService testService = scope.ServiceProvider.GetRequiredService<TestService>();
        await testService.RunAllTestsAsync();

    }
}