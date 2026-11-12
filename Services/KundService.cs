using Microsoft.EntityFrameworkCore;
using Produkter.Data;
using Produkter.Models;

namespace Produkter.Services;

public class KundService(AppDbContext db)
{
    private readonly AppDbContext _db = db;

    public async Task GetAllKunderAsync()
    {
        Console.WriteLine("\nFetching customers...");

        List<Kund> kunder = await _db.Kunder
            .AsNoTracking()
            .ToListAsync();

        Console.WriteLine($"Found {kunder.Count} customers.");

        //foreach (var kund in kunder)
        //{
        //    Console.WriteLine(
        //        $"{kund.KundId}: {kund.Fornamn} " +
        //        $"{kund.Efternamn} - {kund.Epost}");
        //}
    }
}
