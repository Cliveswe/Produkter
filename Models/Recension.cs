
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Produkter.Models;

[Table("recension")]
public class Recension
{
    [Key, Column("recension_id")]
    public int RecensionId { get; set; }

    [Column("produkt_id")]
    public int ProduktId { get; set; }

    [Column("betyg")]
    public short Betyg { get; set; }

    public Produkt? Produkt { get; set; }
}
