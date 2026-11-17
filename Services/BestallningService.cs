using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using Produkter.Data;
using Produkter.Models;
using Produkter.Shared.Dto;

namespace Produkter.Services;

/// <summary>
/// Provides operations for retrieving customer order summaries and creating orders.
/// </summary>
/// <remarks>Order creation and inventory updates are performed within a database transaction.</remarks>
/// <param name="db">The database context used to access and update orders, order lines, and products.</param>
public class BestallningService(AppDbContext db)
{
    /// <summary>
    /// Retrieves order summaries for a customer, ordered by order date from newest to oldest.
    /// </summary>
    /// <param name="kundId">The ID of the customer whose orders are retrieved.</param>
    /// <returns>A task representing the asynchronous operation. The task result contains the customer's order summaries,
    /// including each order's ID, date, status, and total.</returns>
    public async Task<List<BestallningSummaryDto>> GetBestallningSummariesAsync(int kundId)
    {
        return await db.Bestallningar
            .AsNoTracking()
            .Where(b => b.Kund_id == kundId)
            .OrderByDescending(b => b.Bestalld)
            .Select(b => new BestallningSummaryDto
            {
                BestallningId = b.Bestallning_id,
                BestallningDatum = b.Bestalld,
                Status = b.Status,
                Summa = b.Bestallningsrader
                .Sum(r => r.Antal * r.Styckpris)
            })
            .ToListAsync();
    }

    /// <summary>
    /// Creates an order, adds its order lines, and reduces product stock within a transaction.
    /// </summary>
    /// <param name="request">The customer and order lines to include in the order.</param>
    /// <returns>The identifier of the newly created order.</returns>
    /// <exception cref="InvalidOperationException">Thrown when a requested product is not found, an order-line quantity is not positive, or product stock is
    /// insufficient.</exception>
    public async Task<int> CreateBestallningAsync(NewBestallningDto request)
    {
        // Start a database transaction to ensure atomicity of the order creation process
        await using IDbContextTransaction transaction = await db.Database.BeginTransactionAsync();

        try
        {
            // Create a new order (Bestallning) based on the provided DTO
            // Note: The database will generate the default value for Bestalld (current timestamp) and Status ("ny") automatically.
            Bestallning bestallning = new Bestallning
            {
                Kund_id = request.KundId
            };

            db.Bestallningar.Add(bestallning);

            // Save changes to generate the Bestallning_id for the new order
            await db.SaveChangesAsync();

            // Process each order line (Bestallningsrad) in the request
            foreach (NewBestallningsradDto row in request.Bestallningsrader)
            {
                // Retrieve the product from the database
                Produkt? produkt = await db
                    .Produkter
                    .FirstOrDefaultAsync(p =>
                    p.ProduktId == row.ProduktId)
                    ?? throw new InvalidOperationException($"Produkt with ID {row.ProduktId} not found.");

                if (row.Antal <= 0)
                {
                    throw new InvalidOperationException($"Antal must be greater than zero for ProduktId {row.ProduktId}.");
                }

                if (produkt.Lagersaldo < row.Antal)
                {
                    throw new InvalidOperationException($"Not enough stock for ProduktId {row.ProduktId}. " +
                        $"Requested: {row.Antal}, Available: {produkt.Lagersaldo}.");
                }

                // Create a new order line (Bestallningsrad) for the order
                Bestallningsrad bestallningsrad = new Bestallningsrad
                {
                    Bestallning_id = bestallning.Bestallning_id,
                    Produkt_id = produkt.ProduktId,
                    Antal = row.Antal,
                    Styckpris = produkt.Pris
                };

                db.Bestallningsradar.Add(bestallningsrad);

                // Update the product's stock (Lagersaldo)
                produkt.Lagersaldo -= row.Antal;
            }

            // Save all changes to the database
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
            return bestallning.Bestallning_id;
        }
        catch (Exception ex)
        {
            // Rollback the transaction in case of an error
            await transaction.RollbackAsync();
            // Remove pending changes from the failed operation.
            db.ChangeTracker.Clear();
            throw;
        }
    }
}
