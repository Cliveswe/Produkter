using Microsoft.EntityFrameworkCore;
using Produkter.Data;
using Produkter.Models;

namespace Produkter.Services;

public class ProduktService(AppDbContext db)
{
    /// <summary>
    /// Retrieves products in the Kampanj category, including their reviews.
    /// </summary>
    /// <returns>A task representing the asynchronous operation. The task result contains the products in the Kampanj category,
    /// including their reviews.</returns>
    public async Task<List<Produkt>> GetKampanjProdukterAsync()
    {
        Console.WriteLine("ProduktService initialized.");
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
            .Include(p => p.Recensioner)
            .ToListAsync();

        return kampanjProdukter;
    }

    /// <summary>
    /// Reduces the product's price by 20% and adds it to the Kampanj category.
    /// </summary>
    /// <param name="produktId">The ID of the product to update and add to the Kampanj category.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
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
                Console.WriteLine("Product is already in the Kampanj category.");
                await transaction.RollbackAsync();
                return false;
            }

            // Update the product's price by multiplying it with the factor
            int numberOfproduktsUpdated = await db.Produkter
                .Where(p => p.ProduktId == produktId)
                .ExecuteUpdateAsync(s =>
                s.SetProperty(
                    p => p.Pris,
                    p => p.Pris * factor
                    )
                );

            
            if (numberOfproduktsUpdated == 0)
            {
                throw new Exception($"No product found with ID {produktId}");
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
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding product to kampanj: {ex.Message}");
            await transaction.RollbackAsync();

            // Remove pending changes from the failed operation.
            db.ChangeTracker.Clear();
            throw; // Rethrow the exception to be handled by the caller
        }
    }
}
