using Microsoft.EntityFrameworkCore;
using Produkter.Data;

namespace Produkter.Services;

/// <summary>
/// Provides operations for retrieving customer data.
/// </summary>
/// <param name="db">The database context used to access customer data.</param>
public class KundService(AppDbContext db)
{
    /// <summary>
    /// Gets the total number of customers.
    /// </summary>
    /// <returns>A task representing the asynchronous operation, with the total number of customers.</returns>
    public async Task<int> GetAllKunderAsync()
    {
        int numberOfKunder = await db.Kunder.CountAsync();

        return numberOfKunder;
    }
}
