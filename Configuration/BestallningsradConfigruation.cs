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
        builder.ToTable("bestallningsrad", table =>
        {
            table.HasCheckConstraint(
                "CK_Bestallningsrad_Antal",
                "\"antal\" >= 0");
            table.HasCheckConstraint(
                "CK_Bestallningsrad_Styckpris",
                "\"styckpris\" >= 0");
        });

        // Configure the primary key and properties. Primary key is a composite key consisting of bestallning_id and produkt_id
        builder.HasKey(br => new
        {
            br.bestallning_id,
            br.produkt_id
        });
        // Configure the foreign key relationship with Bestallning
        builder.Property(br => br.bestallningsrad_id)
            .HasColumnName("bestallningsrad_id");
        builder.Property(br => br.bestallning_id)
            .HasColumnName("bestallning_id");

        // Unit price and quantity properties.
        builder.Property(br => br.styckpris)
            .HasColumnName("styckpris")
            .HasColumnType("decimal(10, 2)")
            .IsRequired();
        builder.Property(br => br.antal)
            .HasColumnName("antal")
            .HasColumnType("int")
            .IsRequired();

        // Configure the foreign key relationship with bestallning and Produkt.
        builder.HasOne(br => br.Bestallning)
            .WithMany(b => b.Bestallningsrader)
            .HasForeignKey(br => br.bestallning_id)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(br => br.Produkt)
            .WithMany(p => p.Bestallningsrader)
            .HasForeignKey(br => br.produkt_id)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
