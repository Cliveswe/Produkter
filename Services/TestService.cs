using Microsoft.Extensions.DependencyInjection;
using Produkter.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Produkter.Services;

public class TestService(KundService kundService,
    ProduktService produktService)
{
    public async Task RunAllTestsAsync()
    {
        Console.WriteLine("============== Running all tests ==============");

        await TestKunderAsync();
        await TestKanpanjProdukterAsync();
        await TestAddProduktToKanpanjAsync();

        Console.WriteLine("============== Tests completed ================");
    }

    private async Task TestKunderAsync()
    {
        Console.WriteLine("\n--- Test: Get All Customers ---");
        await kundService.GetAllKunderAsync();
    }
    private async Task TestKanpanjProdukterAsync()
    {
        Console.WriteLine("\n--- Test: Get Kampanj Products and Reviews ---");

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
    }

    private async Task TestAddProduktToKanpanjAsync()
    {
        Console.WriteLine("\n--- Test: Add Product to Kampanj Category ---");

        int produktIdToAddToKampanj = 1; // Example product ID to add to the "kampanj" category

        await produktService.AddProduktToKanpanjAsync(produktIdToAddToKampanj);

        Console.WriteLine($"Produkt with ID {produktIdToAddToKampanj} added to the 'kampanj' category and price updated.");


    }
}
