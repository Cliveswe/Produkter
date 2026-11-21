namespace Produkter.Shared.Dto;

public record NewBestallningsradDto
{
    public int ProduktId { get; set; }
    public int Antal { get; set; }
}