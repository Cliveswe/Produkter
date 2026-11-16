namespace Produkter.Models;

public class Bestallning
{
    public int Bestallning_id { get; set; }
    public int Kund_id { get; set; }
    public DateTimeOffset Bestalld { get; set; }
    public string Status { get; set; } = "ny";

    // Navigation properties
    public Kund Kund { get; set; } = null!;
    public ICollection<Bestallningsrad> Bestallningsrader { get; set; } = new List<Bestallningsrad>();
}
