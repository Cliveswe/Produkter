using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Produkter.Models;

namespace Produkter.Configurations;

/// <summary>
/// Configures the database mapping for the Produkt entity.
/// </summary>
/// <remarks>Maps the entity to the produkt table and requires a positive price and a nonnegative stock
/// quantity.</remarks>
public class ProduktConfiguration : IEntityTypeConfiguration<Produkt>
{
    /// <summary>
    /// Configures the database mapping for a product entity.
    /// </summary>
    /// <remarks>The database requires a positive price and a nonnegative stock quantity.</remarks>
    /// <param name="builder">The builder used to configure the product entity.</param>
    public void Configure(EntityTypeBuilder<Produkt> builder)
    {
        builder.ToTable("produkt", table =>
        {
            table.HasCheckConstraint(
                "CK_Produkt_Pris",
                "\"pris\" > 0");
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
