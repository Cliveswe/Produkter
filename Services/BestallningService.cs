using Microsoft.EntityFrameworkCore;
using Produkter.Data;
using Produkter.Shared.Dto;

namespace Produkter.Services;

public class BestallningService(AppDbContext db)
{

    /// <summary>
    /// Retrieves order summaries for a customer, ordered by order date from newest to oldest.
    /// </summary>
    /// <param name="kundId">The identifier of the customer whose orders are retrieved.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the customer's order summaries,
    /// including each order's identifier, date, status, and total amount.</returns>
    public async Task<List<BestallningSummaryDto>> GetBestallningSummariesAsync(int kundId)
    {
        return await db.Bestallningar
            .AsNoTracking()
            .Where(b=>b.Kund_id==kundId)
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


}
