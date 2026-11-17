using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Produkter.Models;

namespace Produkter.Configurations;

/// <summary>
/// Configures the database mapping for the <see cref="Kategori"/> entity.
/// </summary>
/// <remarks>Maps the entity to the <c>kategori</c> table and enforces a unique index on its name.</remarks>
public class KategoriConfiguration : IEntityTypeConfiguration<Kategori>
{
    /// <summary>
    /// Configures the category entity's table, key, properties, and unique name index.
    /// </summary>
    /// <param name="builder">The builder used to configure the category entity.</param>
    public void Configure(EntityTypeBuilder<Kategori> builder)
    {
        builder.ToTable("kategori");
        builder.HasKey(k => k.KategoriId);
        builder.Property(k => k.KategoriId)
            .HasColumnName("kategori_id")
            .UseIdentityAlwaysColumn();
        builder.Property(k => k.Namn)
            .HasColumnName("namn")
            .HasMaxLength(100)
            .IsRequired();
        builder.HasIndex(k => k.Namn)
            .IsUnique();
    }
}
