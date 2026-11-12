using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Produkter.Models;
/// <summary>
/// Representerar en kund.
/// </summary>
public class Kund
{
    public int KundId { get; set; }

    public string Fornamn { get; set; } = null!;

    public string Efternamn { get; set; } = null!;

    public string Epost { get; set; } = null!;

    public string? Ort { get; set; }

    public DateTime Skapad { get; set; }
}
