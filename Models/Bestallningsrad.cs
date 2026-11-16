using System;
using System.Collections.Generic;
using System.Text;

namespace Produkter.Models;

public class Bestallningsrad
{
    public int bestallningsrad_id { get; set; }
    public int bestallning_id { get; set; }
    public int produkt_id { get; set; }
    public int antal { get; set; }
    public decimal styckpris { get; set; }
    
    // Navigation properties
    public Bestallning Bestallning { get; set; }
    public Produkt Produkt { get; set; }
}
