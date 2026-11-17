using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Produkter.Models;

namespace Produkter.Configurations;

/// <summary>
/// Configures the database mapping for <see cref="Bestallning"/> entities.
/// </summary>
public class BestallningConfiguration : IEntityTypeConfiguration<Bestallning>
{
    /// <summary>
    /// Configures the table mapping, key, properties, constraints, and customer relationship for a <see
    /// cref="Bestallning"/> entity.
    /// </summary>
    /// <param name="builder">The builder for the <see cref="Bestallning"/> entity.</param>
    public void Configure(EntityTypeBuilder<Bestallning> builder)
    {
        builder.ToTable("bestallning", table =>
        {
            table.HasCheckConstraint(
                   "CK_Bestallning_Status",
                   "\"status\" IN ('ny', 'betald', 'skickad', 'avbruten')");
        });

        // Configure the primary key and properties
        builder.HasKey(b => b.Bestallning_id);

        builder.Property(b => b.Bestallning_id)
            .HasColumnName("bestallning_id")
            .UseIdentityAlwaysColumn();

        // Configure the foreign key relationship with Kund
        builder.Property(b => b.Kund_id)
            .HasColumnName("kund_id")
            .IsRequired();

        // Configure the properties for bestalld and status
        builder.Property(b => b.Bestalld)
            .HasColumnName("bestalld")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()")
            .ValueGeneratedOnAdd()
            .IsRequired();
        builder.Property(b => b.Status)
            .HasColumnName("status")
            .HasDefaultValue("ny")
            .HasMaxLength(20)
            .IsRequired();

        // Configure the navigation property for Kund
        builder.HasOne(b => b.Kund)
            .WithMany(k => k.Bestallningar)
            .HasForeignKey(b => b.Kund_id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
