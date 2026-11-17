using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Produkter.Models;

namespace Produkter.Configurations;

/// <summary>
/// Configures the entity mapping for order rows.
/// </summary>
/// <remarks>Defines a composite key and order and product relationships. Quantity and unit price must be greater
/// than zero.</remarks>
public class BestallningsradConfiguration : IEntityTypeConfiguration<Bestallningsrad>
{
    /// <summary>
    /// Configures the entity mapping for order rows.
    /// </summary>
    /// <param name="builder">The builder used to configure the order-row entity.</param>
    public void Configure(EntityTypeBuilder<Bestallningsrad> builder)
    {
        builder.ToTable("bestallningsrad", table =>
        {
            table.HasCheckConstraint(
                "CK_Bestallningsrad_Antal",
                "\"antal\" > 0");
            table.HasCheckConstraint(
                "CK_Bestallningsrad_Styckpris",
                "\"styckpris\" > 0");
        });

        // Configure the primary key and properties. Primary key is a composite key consisting of bestallning_id and produkt_id
        builder.HasKey(br => new
        {
            br.Bestallning_id,
            br.Produkt_id
        });

        //
        builder.Property(br => br.Bestallning_id)
            .HasColumnName("bestallning_id");
        builder.Property(br => br.Produkt_id)
            .HasColumnName("produkt_id");


        // Unit price and quantity properties.
        builder.Property(br => br.Styckpris)
            .HasColumnName("styckpris")
            .HasPrecision(10, 2)
            .IsRequired();
        builder.Property(br => br.Antal)
            .HasColumnName("antal")
            .HasColumnType("int")
            .IsRequired();

        // Configure the foreign key relationship with bestallning and Produkt.
        builder.HasOne(br => br.Bestallning)
            .WithMany(b => b.Bestallningsrader)
            .HasForeignKey(br => br.Bestallning_id)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(br => br.Produkt)
            .WithMany(p => p.Bestallningsrader)
            .HasForeignKey(br => br.Produkt_id)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
