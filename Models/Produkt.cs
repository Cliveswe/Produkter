
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Produkter.Models;

public class Produkt
{
    public int ProduktId { get; set; }
    public string Namn { get; set; } = "";
    public decimal Pris { get; set; }
    public int lagersaldo { get; set; }

    //Navigation property for the many-to-many relationship with Kategori
    public ICollection<ProduktKategori> ProduktKategorier { get; set; } = new List<ProduktKategori>();
    public ICollection<Recension> Recensioner { get; set; } = new List<Recension>();
} 
