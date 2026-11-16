namespace Produkter.Models;

public class Bestallningsrad
{
    public int Bestallning_id { get; set; }
    public int Produkt_id { get; set; }
    public int Antal { get; set; }
    public decimal Styckpris { get; set; }
    
    // Navigation properties
    public Bestallning Bestallning { get; set; } = null!;
    public Produkt Produkt { get; set; } = null!;
}
