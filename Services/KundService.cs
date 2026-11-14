using Microsoft.EntityFrameworkCore;
using Produkter.Data;
using Produkter.Models;
using System.ComponentModel.DataAnnotations;

namespace Produkter.Services;

public class KundService(AppDbContext db)
{
    //private readonly AppDbContext _db = db;

    public async Task GetAllKunderAsync()
    {
        Console.WriteLine("\nFetching customers...");
        await db.Kunder.AsNoTracking()
            .ToListAsync()
            .ContinueWith(task =>
            {
                if (task.IsFaulted)
                {
                    Console.WriteLine($"Error fetching customers: {task.Exception?.GetBaseException().Message}");
                    return;
                }
                List<Kund> kunder = task.Result;
                Console.WriteLine($"Found {kunder.Count} customers.");
            });

        //var kunder = await _db.Kunder
        //    .AsNoTracking()
        //    .ToListAsync();

        //Console.WriteLine($"Found {kunder.Count} customers.");

        //foreach (var kund in kunder)
        //{
        //    Console.WriteLine(
        //        $"{kund.KundId}: {kund.Fornamn} " +
        //        $"{kund.Efternamn} - {kund.Epost}");
        //}
    }
}
