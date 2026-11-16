using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Produkter.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Produkter.Configurations;

public class BestallningConfigruation : IEntityTypeConfiguration<Bestallning>
{
    public void Configure(EntityTypeBuilder<Bestallning> builder)
    {
        builder.ToTable("bestallning", table =>
        {
            table.HasCheckConstraint(
                   "CK_Bestallning_Status",
                   "\"status\" IN ('ny', 'betald', 'skickad', 'avbruten')");
        });

        // Configure the primary key and properties
        builder.HasKey(b => b.bestallning_id);

        builder.Property(b => b.bestallning_id)
            .HasColumnName("bestallning_id")
            .UseIdentityAlwaysColumn();

        // Configure the foreign key relationship with Kund
        builder.Property(b => b.kund_id)
            .HasColumnName("kund_id")
            .IsRequired();

        // Configure the properties for bestalld and status
        builder.Property(b => b.bestalld)
            .HasColumnName("bestalld")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()")
            .IsRequired();
        builder.Property(b => b.status)
            .HasColumnName("status")
            .HasDefaultValue("ny")
            .HasMaxLength(20)
            .IsRequired();

        // Configure the navigation property for Kund
        builder.HasOne(b => b.Kund)
            .WithMany(k => k.Bestallningar)
            .HasForeignKey(b => b.kund_id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
