using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace Produkter.Models;

public class Bestallning
{
    public int bestallning_id { get; set; }
    public int kund_id { get; set; }
    public DateTimeOffset bestalld { get; set; }
    public string status { get; set; } = "ny";

    // Navigation properties
    public Kund Kund { get; set; } = null!;
    public ICollection<Bestallningsrad> Bestallningsrader { get; set; } = new List<Bestallningsrad>();
}
