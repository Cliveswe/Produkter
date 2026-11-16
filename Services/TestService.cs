using Produkter.Models;
using Produkter.Shared.Dto;

namespace Produkter.Services;

public class TestService(KundService kundService,
    ProduktService produktService,
    BestallningService bestallningService)
{
    public async Task RunAllTestsAsync()
    {
        Console.WriteLine("============== Running all tests ==============");

        await TestKunderAsync();
        await TestKanpanjProdukterAsync();

        int produktIdToAddToKampanj = 1; // Replace with a valid product ID from your database
        await TestAddProduktToKanpanjAsync(produktIdToAddToKampanj);

        int kundId = 1; // Replace with a valid customer ID from your database
        await TestBestallningarAsync(kundId);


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

    private async Task TestAddProduktToKanpanjAsync(int produktIdToAddToKampanj)
    {
        Console.WriteLine($"\n--- Test: Add Product: {produktIdToAddToKampanj} to Kampanj Category ---");

        await produktService.AddProduktToKanpanjAsync(produktIdToAddToKampanj);

        Console.WriteLine($"Produkt with ID {produktIdToAddToKampanj} added to the 'kampanj' category and price updated.");
    }

    private async Task TestBestallningarAsync(int kundId)
    {
        Console.WriteLine($"\n--- Test: Get Customer: {kundId} Orders ---");

        List<BestallningSummaryDto> bestallningar = await bestallningService
            .GetBestallningSummariesAsync(kundId);

        if (bestallningar.Count == 0)
        {
            Console.WriteLine($"No orders found for customer ID {kundId}.");
            return;
        }

        foreach (var bestallning in bestallningar)
        {
            Console.WriteLine(
                $"Order ID: {bestallning.BestallningId}, " +
                $"Date: {bestallning.BestallningDatum}, " +
                $"Status: {bestallning.Status}, " +
                $"Total: {bestallning.Summa}");
        }
    }
}
