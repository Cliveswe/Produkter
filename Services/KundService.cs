using Microsoft.EntityFrameworkCore;
using Produkter.Data;
using Produkter.Models;
using System.ComponentModel.DataAnnotations;

namespace Produkter.Services;

public class KundService(AppDbContext db)
{
    public async Task GetAllKunderAsync()
    {
        Console.WriteLine("\nFetching customers...");

        try
        {
            int numberOfKunder = await db.Kunder.CountAsync();
            Console.WriteLine($"Number of customers: {numberOfKunder}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching customers: {ex.Message}");
        }

        return;

    }
}
