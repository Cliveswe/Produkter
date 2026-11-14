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
    public DateTime Skapad { get; set; }

    // Navigation property for the one-to-many relationship with Recension
    public ICollection<Recension> Recensioner { get; set; } = new List<Recension>();
}
