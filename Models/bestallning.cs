using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;

namespace Produkter.Models;

public class Bestallning
{
    //TODO: Add properties for Bestallning class
    //TODO: Add configuration for Bestallning class in the DbContext
    public int pkund_id { get; set; }
    public DateTime bestalld { get; set; }
    public string status { get; set; } = "ny";
}
