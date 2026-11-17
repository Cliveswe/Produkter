using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Produkter.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Produkter.Configurations;

/// <summary>
/// Configures the entity mapping for the many-to-many relationship between products and categories.
/// </summary>
public class ProduktKategoriConfiguration : IEntityTypeConfiguration<ProduktKategori>
{
    /// <summary>
    /// Configures the product-category join entity.
    /// </summary>
    /// <param name="builder">The entity type builder to configure.</param>
    public void Configure(EntityTypeBuilder<ProduktKategori> builder)
    {
        builder.ToTable("produkt_kategori");
        builder.HasKey(pk => new 
        {
            pk.ProduktId, pk.KategoriId 
        });
        builder.Property(pk => pk.ProduktId)
            .HasColumnName("produkt_id");
        builder.Property(pk => pk.KategoriId)
            .HasColumnName("kategori_id");
        builder.HasOne(pk => pk.Produkt)
            .WithMany(p => p.ProduktKategorier)
            .HasForeignKey(pk => pk.ProduktId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(pk => pk.Kategori)
            .WithMany(k => k.ProduktKategorier)
            .HasForeignKey(pk => pk.KategoriId)
            .OnDelete(DeleteBehavior.Cascade);
    }

}
