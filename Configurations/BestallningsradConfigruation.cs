using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Produkter.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Produkter.Configurations;

public class BestallningsradConfiguration : IEntityTypeConfiguration<Bestallningsrad>
{
    public void Configure(EntityTypeBuilder<Bestallningsrad> builder)
    {
        builder.ToTable("bestallningsrad");
        builder.HasKey(br => new
        {
            br.bestallning_id,
            br.produkt_id
        }); 
        builder.Property(br => br.bestallningsrad_id)
            .HasColumnName("bestallningsrad_id");
        builder.Property(br => br.bestallning_id)
            .HasColumnName("bestallning_id");

    }
}
