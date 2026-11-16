using Produkter.Data;
using Produkter.Shared.Dto;

namespace Produkter.Services;

public class BestallningService(AppDbContext db)
{

    public async Task<List<BestallningSummary>> GetBestallningSummariesAsync()
    {
        //TODO: Add query to retrieve all orders with their summaries (BestallningSummary).

        return null;
    }

}
