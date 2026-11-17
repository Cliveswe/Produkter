using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Produkter.Models;

namespace Produkter.Configurations;

/// <summary>
/// Configures the entity mapping for customers.
/// </summary>
/// <remarks>Maps the entity to the <c>kund</c> table. Email addresses are unique, and the creation timestamp
/// defaults to the current time.</remarks>
public class KundConfiguration : IEntityTypeConfiguration<Kund>
{
    /// <summary>
    /// Configures the entity mapping for customers.
    /// </summary>
    /// <remarks>Maps the entity to the <c>kund</c> table. Email addresses are unique, and the creation
    /// timestamp defaults to the current time.</remarks>
    /// <param name="builder">The builder used to configure the <see cref="Kund"/> entity.</param>
    public void Configure(EntityTypeBuilder<Kund> builder)
    {
        builder.ToTable("kund");
        builder.HasKey(k => k.KundId);
        builder.Property(k => k.KundId)
            .HasColumnName("kund_id")
            .UseIdentityAlwaysColumn();
        builder.Property(k => k.Fornamn)
            .HasColumnName("fornamn")
            .HasMaxLength(50)
            .IsRequired();
        builder.Property(k => k.Efternamn)
            .HasColumnName("efternamn")
            .HasMaxLength(50)
            .IsRequired();
        builder.Property(k => k.Epost)
            .HasColumnName("epost")
            .HasMaxLength(255)
            .IsRequired();
        builder.HasIndex(k => k.Epost)
            .IsUnique();
        builder.Property(k => k.Ort)
            .HasColumnName("ort")
            .HasMaxLength(50);
        builder.Property(k => k.Skapad)
            .HasColumnName("skapad")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()")
            .IsRequired();
    }
}
