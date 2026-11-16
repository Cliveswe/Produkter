
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Produkter.Models;

public class Recension
{
    public int RecensionId { get; set; }
    public int ProduktId { get; set; }
    public int KundId { get; set; }
    public short Betyg { get; set; } //mapped to smallint in the PostgreSQL database
    public string? kommentar { get; set; } //nullable string, can be null if no comment is provided
    public DateTimeOffset Skapad { get; set; } //mapped to timestamp with time zone in the PostgreSQL database

    // Navigation property for the many-to-one relationship with Produkt
    public Produkt Produkt { get; set; } = null!;
    public Kund Kund { get; set; } = null!;
}
