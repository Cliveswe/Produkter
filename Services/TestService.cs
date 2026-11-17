using Produkter.Models;
using Produkter.Shared.Dto;
using Produkter.Extensions;

namespace Produkter.Services;

public class TestService(KundService kundService,
    ProduktService produktService,
    BestallningService bestallningService)
{
    public async Task RunAllTestsAsync()
    {
        "Running all tests".WriteSection();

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

        "Tests completed".WriteSection();
    }

    private async Task TestKunderAsync()
    {
        "Get all customers".ToUpper().WriteSection();

        int numberOfKunder = await kundService.GetAllKunderAsync();

        $"Number of customers: {numberOfKunder}".WriteSuccess();
    }
    private async Task TestKampanjProdukterAsync()
    {
        "Get Kampanj Products and Reviews".ToUpper().WriteInfo();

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
        $"Add Product: {produktIdToAddToKampanj} to Kampanj Category".ToUpper().WriteInfo();

        bool added = await produktService.AddProduktToKampanjAsync(produktIdToAddToKampanj);

        if (added)
        {
            $"Product with ID {produktIdToAddToKampanj} added to the 'kampanj' category and price updated.".WriteSuccess();
        }
        else
        {
            $"Product {produktIdToAddToKampanj} was already in Kampanj. No changes were made.".WriteWarning();
        }
    }

    private async Task TestBestallningarAsync(int kundId)
    {
        $"Get Customer: {kundId} Orders".ToUpper().WriteInfo();

        List<BestallningSummaryDto> bestallningar = await bestallningService
            .GetBestallningSummariesAsync(kundId);

        if (bestallningar.Count == 0)
        {
            $"No orders found for customer ID {kundId}.".WriteWarning();
            return;
        }

        foreach (BestallningSummaryDto bestallning in bestallningar)
        {
            string bestallningInfo = $"Order ID: {bestallning.BestallningId}, " +
                $"Date: {bestallning.BestallningDatum}, " +
                $"Status: {bestallning.Status}," +
                $" Total: {bestallning.Summa}";
            bestallningInfo.WriteInfo();
        }
    }


    private async Task TestCreateBestallningAsync(int kundId, List<(int ProduktId, int Antal)> orderLines)
    {
        $"Create Order for Customer: {kundId}".ToUpper().WriteInfo();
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

            $"Order created successfully with ID: {bestallningId}".WriteSuccess();
        }
        catch (InvalidOperationException ex)
        {
            "EXPECTED FAILURE TEST:".WriteWarning();
            ex.Message.WriteError();
            "Order creation failed as expected.".WriteInfo();
        }
    }
}
