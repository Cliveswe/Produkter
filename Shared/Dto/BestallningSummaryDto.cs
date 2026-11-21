namespace Produkter.Shared.Dto;

public record BestallningSummaryDto
{
    public int BestallningId { get; set; }
    public DateTimeOffset BestallningDatum { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Summa { get; set; }

}
