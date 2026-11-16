using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace Produkter.Models;
public class Kund
{
    public int KundId { get; set; }
    public string Fornamn { get; set; } = null!;
    public string Efternamn { get; set; } = null!;
    public string Epost { get; set; } = null!;
    public string? Ort { get; set; }
    public DateTimeOffset Skapad { get; set; }

    // Navigation properties for the one-to-many relationships with Recension and Bestallning
    public ICollection<Recension> Recensioner { get; set; } = new List<Recension>();
    public ICollection<Bestallning> Bestallningar { get; set; } = new List<Bestallning>();
}
