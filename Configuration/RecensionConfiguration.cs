using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Produkter.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Produkter.Configurations;

/// <summary>
/// Configures the database mapping for <see cref="Recension"/> entities.
/// </summary>
/// <remarks>Reviews are stored in the <c>recension</c> table. Ratings must be between 1 and 5, and each customer
/// can review a product only once.</remarks>
public class RecensionConfiguration : IEntityTypeConfiguration<Recension>
{
    /// <summary>
    /// Configures the entity mapping for <see cref="Recension"/>.
    /// </summary>
    /// <remarks>Reviews are stored in the <c>recension</c> table. The rating must be between 1 and 5, and
    /// each customer can review a product only once.</remarks>
    /// <param name="builder">The builder used to configure the entity mapping.</param>
    public void Configure(EntityTypeBuilder<Recension> builder)
    {
        builder.ToTable("recension", table =>
        {
            table.HasCheckConstraint(
                "CK_Recension_Betyg",
                "\"betyg\" >= 1 AND \"betyg\" <= 5"
            );
        });
        // Configure the primary key and properties
        builder.HasKey(r => r.RecensionId);

        builder.Property(r => r.RecensionId)
            .HasColumnName("recension_id")
            .UseIdentityAlwaysColumn();

        // Configure the foreign key relationship with Produkt
        builder.Property(r => r.ProduktId)
            .HasColumnName("produkt_id")
            .IsRequired();
        builder.Property(r => r.KundId)
            .HasColumnName("kund_id")
            .IsRequired();

        // Configure the properties for Betyg and Kommentar
        builder.Property(r => r.Betyg)
            .HasColumnName("betyg")
            .HasColumnType("smallint")
            .IsRequired();
        builder.Property(r => r.kommentar)
            .HasColumnName("kommentar")
            .HasColumnType("text");

        // Configure the property for Skapad with default value
        builder.Property(r => r.Skapad)
            .HasColumnName("skapad")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()")
            .IsRequired();

        // Configure the navigation property for Produkt
        builder.HasOne(r => r.Produkt)
            .WithMany(p => p.Recensioner)
            .HasForeignKey(r => r.ProduktId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure the navigation property for Kund
        builder.HasOne(r => r.Kund)
            .WithMany(k => k.Recensioner)
            .HasForeignKey(r => r.KundId)
            .OnDelete(DeleteBehavior.Cascade);

        // A customer can only leave one review per product, so we can enforce this
        // with a unique constraint on the combination of ProduktId and KundId
        builder.HasAlternateKey(r => new
        {
            r.ProduktId,
            r.KundId
        })
            .HasName("recension_en_per_kund_och_produkt");
    }
}
