using DotNetEnv;
using FluentNHibernate.Cfg.Db;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Produkter.Configuration;
using Produkter.Data;
using Produkter.Extensions;
using Produkter.Models;
using Produkter.Services;
using System.Data.Common;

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

        KundService kundService =
            scope.ServiceProvider.GetRequiredService<KundService>();

        // Execute database operations
        await kundService.GetAllKunderAsync();

    }
}