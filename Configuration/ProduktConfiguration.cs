using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Produkter.Models;
using System;
using System.Collections.Generic;
using System.Text;


namespace Produkter.Configurations;

public class ProduktConfiguration : IEntityTypeConfiguration<Produkt>
{
    public void Configure(EntityTypeBuilder<Produkt> builder)
    {
        builder.ToTable("produkt", table =>
        {
            table.HasCheckConstraint(
                "CK_Produkt_Pris",
                "\"pris\" >= 0");
            table.HasCheckConstraint(
                "CK_Produkt_Lagersaldo",
                "\"lagersaldo\" >= 0");
        });

        builder.HasKey(p => p.ProduktId);
        builder.Property(p => p.ProduktId)
            .HasColumnName("produkt_id")
            .UseIdentityAlwaysColumn();      
        builder.Property(p => p.Namn)
            .HasColumnName("namn")
            .HasMaxLength(100)
            .IsRequired();
        builder.Property(p => p.Pris)
            .HasColumnName("pris")
            .HasPrecision(10, 2)
            .IsRequired();
        builder.Property(p => p.Lagersaldo)
            .HasColumnName("lagersaldo")
            .HasDefaultValue(0)
            .IsRequired();
    }
}
