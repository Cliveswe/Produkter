using DotNetEnv;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Npgsql;
using Produkter.Configuration;
using Produkter.Data;
using Produkter.Extensions;
using Produkter.Models;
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

        KundService kundService =
            scope.ServiceProvider.GetRequiredService<KundService>();

        // Execute database operations
        await kundService.GetAllKunderAsync();

        ProduktService produktService =
            scope.ServiceProvider.GetRequiredService<ProduktService>();

        List<Produkt> kampanjProdukter = await produktService.GetKompanjProdukterAsync();

        foreach (Produkt produkt in kampanjProdukter)
        {
            double? snitt = produkt.Recensioner.Count > 0
            ? produkt.Recensioner.Average(r => r.Betyg)
            : null;

            string snittText = snitt.HasValue ? snitt.Value.ToString("0.00") : "No reviews";

            Console.WriteLine(
                $"Produkt: {produkt.Namn} : {produkt.Recensioner.Count} recensioner, Snittbetyg: {snittText}");
        }

        int produktIdToAddToKampanj = 1; // Example product ID to add to the "kampanj" category
        await produktService.AddProduktToKanpanjAsync(produktIdToAddToKampanj);
        Console.WriteLine($"Produkt with ID {produktIdToAddToKampanj} added to the 'kampanj' category and price updated.");
    }
}