
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Produkter.Models;

public class ProduktKategori
{
    public int ProduktId { get; set; }
    public int KategoriId { get; set; }

    // Navigation properties
    public Produkt Produkt { get; set; } = null!;
    public Kategori Kategori { get; set; } = null!;
}
