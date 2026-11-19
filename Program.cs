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
        "Starting application...".WriteSection();

        // Load environment variables from .env file
        string connectionString = DatabaseConfiguration.GetConnectionString();

        // Configure dependency injection
        HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

        // Configure logging to disable EF Core command and transaction logs
        builder.Logging.AddApplicationLogging();

        // Add application services and configure the database context
        builder.Services.AddApplicationServices(connectionString);

        // Build the application
        using IHost app = builder.Build();

        // Resolve TestService. DI creates its required service dependencies
        // and the shared scoped AppDbContext.
        await using var scope = app.Services.CreateAsyncScope();

        // Resolve the TestService and run all tests
        TestService testService = scope.ServiceProvider.GetRequiredService<TestService>();
        await testService.RunAllTestsAsync();

    }
}