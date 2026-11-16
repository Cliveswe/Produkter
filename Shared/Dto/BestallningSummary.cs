namespace Produkter.Shared.Dto;

public class BestallningSummary
{
    public int BestallningId { get; set; }
    public DateTime BestallningDatum { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Summa { get; set; }

}
