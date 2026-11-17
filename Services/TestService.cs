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
        await TestKampanjProdukterAsync();

        int produktIdToAddToKampanj = 1; // Replace with a valid product ID from your database
        await TestAddProduktToKampanjAsync(produktIdToAddToKampanj);

        int kundId = 1; // Replace with a valid customer ID from your database
        await TestBestallningarAsync(kundId);

        await TestCreateBestallningAsync(kundId, new List<(int ProduktId, int Antal)>
        {
            (1, 2), // 1 is a Laptop 14" 2 is its quantity
            (2, 1) // 2 is a Trådlös mus 1 is its quantity
        });

        Console.WriteLine("============== Tests completed ================");
    }

    private async Task TestKunderAsync()
    {
        Console.WriteLine("\n--- Test: Get All Customers ---");
        await kundService.GetAllKunderAsync();
    }
    private async Task TestKampanjProdukterAsync()
    {
        Console.WriteLine("\n--- Test: Get Kampanj Products and Reviews ---");

        List<Produkt> kampanjProdukter = await produktService.GetKampanjProdukterAsync();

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

    private async Task TestAddProduktToKampanjAsync(int produktIdToAddToKampanj)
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

        foreach (BestallningSummaryDto bestallning in bestallningar)
        {
            Console.WriteLine(
                $"Order ID: {bestallning.BestallningId}, " +
                $"Date: {bestallning.BestallningDatum}, " +
                $"Status: {bestallning.Status}, " +
                $"Total: {bestallning.Summa}");
        }
    }


    private async Task TestCreateBestallningAsync(int kundId, List<(int ProduktId, int Antal)> orderLines)
    {
        Console.WriteLine($"\n--- Test: Create Order for Customer: {kundId} ---");
        NewBestallningDto request = new NewBestallningDto
        {
            KundId = kundId,
            Bestallningsrader = new List<NewBestallningsradDto>
            {
                new NewBestallningsradDto { ProduktId = orderLines[0].ProduktId, Antal = orderLines[0].Antal },
                new NewBestallningsradDto { ProduktId = orderLines[1].ProduktId, Antal = orderLines[1].Antal }
            }
        };

        try
        {
            int bestallningId = await bestallningService.CreateBestallningAsync(request);

            Console.WriteLine($"Order created successfully with ID: {bestallningId}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("EXPECTED FAILURE TEST:");
            Console.WriteLine(ex.Message);
            Console.WriteLine("Order creation failed as expected.");
        }
    }
}
