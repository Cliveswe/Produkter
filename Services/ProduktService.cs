using Microsoft.EntityFrameworkCore;
using Produkter.Data;
using Produkter.Models;

namespace Produkter.Services;

/// <summary>
/// Provides operations for products in the Kampanj category.
/// </summary>
/// <param name="db">The database context used to access products and categories.</param>
public class ProduktService(AppDbContext db)
{
    /// <summary>
    /// Retrieves products in the Kampanj category, including their reviews.
    /// </summary>
    /// <returns>A task that represents the asynchronous operation. The task result contains the products in the Kampanj category.</returns>
    public async Task<List<Produkt>> GetKampanjProdukterAsync()
    {
        //Find the category ID for "kampanj"
        int kampanjId = await db.Kategorier
            .Where(k => k.Namn == "Kampanj")
            .Select(k => k.KategoriId)
            .SingleAsync();

        // Fetch products that belong to the "kampanj" category, including their reviews
        List<Produkt> kampanjProdukter = await db.Produkter
            .AsNoTracking()
            .Where(p => db.ProduktKategorier.Any(pk =>
                pk.ProduktId == p.ProduktId &&
                pk.KategoriId == kampanjId
            ))
            .Include(p => p.Recensioner) //Eager loading to memory.
            .ToListAsync();

        return kampanjProdukter;
    }

    /// <summary>
    /// Adds a product to the Kampanj category and reduces its price by 20%.
    /// </summary>
    /// <param name="produktId">The ID of the product to add to the Kampanj category.</param>
    /// <returns>true if the product is added; otherwise, false if it is already in the Kampanj category.</returns>
    public async Task<bool> AddProduktToKampanjAsync(int produktId)
    {
        decimal factor = 0.8m; // 20% reduction

        // Find the category ID for "kampanj"
        int kampanjId = await db.Kategorier
            .Where(k => k.Namn == "Kampanj")
            .Select(k => k.KategoriId)
            .SingleAsync();

        // Start transaction
        await using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            // Check whether the product is already in the Kampanj category.
            bool alreadyInKampanj = await db.ProduktKategorier
                .AnyAsync(pk =>
                    pk.ProduktId == produktId &&
                    pk.KategoriId == kampanjId);

            if (alreadyInKampanj)
            {
                await transaction.RollbackAsync();
                return false;
            }

            // Update the product's price by multiplying it with the factor
            int numberOfProductsUpdated = await db.Produkter
                .Where(p => p.ProduktId == produktId)
                .ExecuteUpdateAsync(s =>
                s.SetProperty(
                    p => p.Pris,
                    p => p.Pris * factor
                    )
                );


            if (numberOfProductsUpdated == 0)
            {
                throw new InvalidOperationException(
                    $"No product found with ID {produktId}"
                    );
            }

            // Add the product to the "kampanj" category
            db.ProduktKategorier.Add(new ProduktKategori
            {
                ProduktId = produktId,
                KategoriId = kampanjId
            });

            // Save changes and commit transaction
            await db.SaveChangesAsync();
            await transaction.CommitAsync();

            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            // Remove pending changes from the failed operation.
            db.ChangeTracker.Clear();
            throw; // Rethrow the exception to be handled by the caller
        }
    }
}
