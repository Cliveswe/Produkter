
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Produkter.Models;

[Table("produkt_kategori")]
public class ProduktKategori
{
    [Column("produkt_id")]
    public int ProduktId { get; set; }

    [Column("kategori_id")]
    public int KategoriId { get; set; }
}
