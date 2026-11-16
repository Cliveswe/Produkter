using Microsoft.EntityFrameworkCore;
using Produkter.Data;
using Produkter.Shared.Dto;

namespace Produkter.Services;

public class BestallningService(AppDbContext db)
{

    public async Task<List<BestallningSummaryDto>> GetBestallningSummariesAsync(int kundId)
    {
        return await db.Bestallningar
            .AsNoTracking()
            .Where(b=>b.Kund_id==kundId)
            .OrderByDescending(b => b.Bestalld)
            .Select(b=>new BestallningSummaryDto
            {
                BestallningId = b.Bestallning_id,
                BestallningDatum = b.Bestalld,
                Status = b.Status,
                Summa = b.Bestallningsrader
                .Select(r => r.Antal * r.Styckpris)
                .DefaultIfEmpty(0m)
                .Sum()
            })
            .ToListAsync();
    }

}
