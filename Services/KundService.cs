using Microsoft.EntityFrameworkCore;
using Produkter.Data;

namespace Produkter.Services;

public class KundService(AppDbContext db)
{
    public async Task<int> GetAllKunderAsync()
    {
        int numberOfKunder = await db.Kunder.CountAsync();

        return numberOfKunder;
    }
}
