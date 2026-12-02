using Microsoft.EntityFrameworkCore;
using Produkter.Data;
using Produkter.Extensions;
using Produkter.Models;
using Produkter.Shared.Dto;
using System.Diagnostics;

namespace Produkter.Services;

/// <summary>
/// Runs integration tests for customer orders, order creation, and loading strategies.
/// </summary>
/// <param name="bestallningService">Provides order retrieval and creation operations.</param>
/// <param name="dbContextFactory">Creates database contexts for loading strategy tests.</param>
/// <param name="queryCounter">Tracks SQL commands executed during loading strategy tests.</param>
public class TestService(
    BestallningService bestallningService,
    IDbContextFactory<AppDbContext> dbContextFactory,
    QueryCounterInterceptor queryCounter
    )
{
    /// <summary>
    /// Runs the customer, campaign product, and order tests.
    /// </summary>
    /// <remarks>Uses product and customer IDs and order details defined in the method.</remarks>
    /// <returns>A task representing the asynchronous test run.</returns>
    public async Task RunAllTestsAsync()
    {
        "Running all tests".WriteSection();

        int kundId = 1; // Replace with a valid customer ID from your database
        // Test the retrieval of customer orders
        await TestBestallningarAsync(kundId);


        // Test the creation of an order for the customer with specified product IDs and quantities
        await TestCreateBestallningAsync(kundId, new List<(int ProduktId, int Antal)>
        {
            (1, 2), // 1 is a Laptop 14" 2 is its quantity
            (2, 1) // 2 is a Trådlös mus 1 is its quantity
        });

        // Test the comparison of lazy and eager loading strategies for the customer's orders
        await TestCompareLoadingStrategiesAsync(kundId);

        // Test the chosen loading strategy (eager loading) for the customer's orders
        await TestChosenLoadingStrategyAsync(kundId);

        "Tests completed".WriteSection();
    }

    /// <summary>
    /// Compares lazy and eager loading for a customer's orders and reports the order count, SQL command count, and
    /// elapsed time for each strategy.
    /// </summary>
    /// <param name="kundId">The ID of the customer whose orders are loaded.</param>
    /// <returns>A task that represents the asynchronous comparison operation.</returns>
    private async Task TestCompareLoadingStrategiesAsync(int kundId)
    {
        "COMPARE LAZY AND EAGER LOADING".WriteSection();

        // Measure manual lazy loading (N+1 queries).
        await using (AppDbContext db = await dbContextFactory.CreateDbContextAsync())
        {
            BestallningService service = new BestallningService(db);

            queryCounter.Reset();

            Stopwatch stopwatch = Stopwatch.StartNew();

            List<Bestallning> bestallningar =
                await service.GetBestallningarLazyAsync(kundId);

            stopwatch.Stop();


            "LAZY LOADING RESULTS".WriteInfo();
            $"Orders loaded: {bestallningar.Count}".WriteInfo();
            $"SQL commands: {queryCounter.CommandCount}".WriteInfo();
            $"Elapsed time: {stopwatch.Elapsed.TotalMilliseconds:F2} ms".WriteInfo();
        }

        // Measure eager loading (Include).
        await using (AppDbContext db = await dbContextFactory.CreateDbContextAsync())
        {
            BestallningService service = new BestallningService(db);

            queryCounter.Reset();

            Stopwatch stopwatch = Stopwatch.StartNew();

            List<Bestallning> bestallningar =
                await service.GetBestallningarWithEagerLoadingAsync(kundId);

            stopwatch.Stop();

            "EAGER LOADING RESULTS".WriteInfo();
            $"Orders loaded: {bestallningar.Count}".WriteInfo();
            $"SQL commands: {queryCounter.CommandCount}".WriteInfo();
            $"Elapsed time: {stopwatch.Elapsed.TotalMilliseconds:F2} ms".WriteInfo();
        }
    }

    /// <summary>
    /// Loads and reports a customer's orders using eager loading, including query count and elapsed time.
    /// </summary>
    /// <param name="kundId">The identifier of the customer whose orders are loaded.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    private async Task TestChosenLoadingStrategyAsync(int kundId)
    {
        "FINAL TEST: EAGER LOADING".WriteSection();

        await using (AppDbContext db =
            await dbContextFactory.CreateDbContextAsync())
        {
            BestallningService service = new BestallningService(db);

            queryCounter.Reset();

            Stopwatch stopwatch = Stopwatch.StartNew();

            List<Bestallning> bestallningar =
                await service.GetBestallningarWithEagerLoadingAsync(kundId);

            stopwatch.Stop();

            $"Orders loaded: {bestallningar.Count}".WriteInfo();
            $"SQL commands: {queryCounter.CommandCount}".WriteInfo();
            $"Elapsed time: {stopwatch.Elapsed.TotalMilliseconds:F2} ms".WriteInfo();

            foreach (Bestallning bestallning in bestallningar)
            {
                $"Order ID: {bestallning.Bestallning_id}".WriteInfo();

                foreach (Bestallningsrad rad in bestallning.Bestallningsrader)
                {
                    string radInfo = $"  Product ID: {rad.Produkt_id}, " +
                        $"Quantity: {rad.Antal}, " +
                        $"Unit price: {rad.Styckpris:C}, " +
                        $"Line total: {rad.Antal * rad.Styckpris:C}";
                    radInfo.WriteInfo();
                }
            }
        }
    }

    /// <summary>
    /// Retrieves and logs order summaries for a customer.
    /// </summary>
    /// <param name="kundId">The ID of the customer whose orders are retrieved.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    private async Task TestBestallningarAsync(int kundId)
    {
        $"GET CUSTOMER: {kundId} ORDERS".WriteInfo();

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

    /// <summary>
    /// Creates an order for a customer and reports the result.
    /// </summary>
    /// <remarks>Insufficient stock is treated as an expected failure; other business rule failures are
    /// rethrown.</remarks>
    /// <param name="kundId">The identifier of the customer placing the order.</param>
    /// <param name="orderLines">The product identifiers and quantities to include in the order.</param>
    /// <returns>A task that represents the asynchronous order creation operation.</returns>
    private async Task TestCreateBestallningAsync(int kundId, List<(int ProduktId, int Antal)> orderLines)
    {
        $"CREATE ORDER FOR CUSTOMER: {kundId}".WriteInfo();
        NewBestallningDto request = new NewBestallningDto
        {
            KundId = kundId,
            Bestallningsrader = orderLines
            .Select(line => new NewBestallningsradDto
            {
                ProduktId = line.ProduktId,
                Antal = line.Antal
            }).ToList()
        };

        try
        {
            int bestallningId = await bestallningService.CreateBestallningAsync(request);
            $"Order created successfully with ID: {bestallningId}".WriteSuccess();
        }

        catch (InvalidOperationException ex)
        {
            // This is a fragile solution because it depends on the exact wording of the exception.
            if (ex.Message.StartsWith("Not enough stock"))
            {
                "EXPECTED FAILURE!".WriteWarning();
                ex.Message.WriteError();
                "Order creation was correctly rejected due to insufficient stock.".WriteSuccess();
            }
            else
            {
                "UNEXPECTED BUSINESS RULE FAILURE".WriteError();
                ex.Message.WriteError();

                throw;
            }
        }

    }
}
