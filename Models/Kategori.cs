
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Produkter.Models;

[Table("kategori")]
public class Kategori
{
    [Key, Column("kategori_id")]
    public int KategoriId { get; set; }

    [Column("namn")]
    public string Namn { get; set; } = "";
}
