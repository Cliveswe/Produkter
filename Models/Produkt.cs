
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Produkter.Models;

[Table("produkt")]
public class Produkt
{
    [Key, Column("produkt_id")]
    public int ProduktId { get; set; }

    [Column("namn")]
    public string Namn { get; set; } = "";

    [Column("pris")]
    public decimal Pris { get; set; }

    public List<Recension> Recensioner { get; set; } = new();
}
