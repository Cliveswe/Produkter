
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Produkter.Models;

public class Kategori
{
    public int KategoriId { get; set; }
    public string Namn { get; set; } = "";
}
