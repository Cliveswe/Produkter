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

        // Configure the foreign key relationship with Kund
        builder.Property(b => b.kund_id)
            .HasColumnName("kund_id")
            .IsRequired();

        // Configure the properties for bestalld and status
        builder.Property(b => b.bestalld)
            .HasColumnName("bestalld")
            .IsRequired()
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()");
        builder.Property(b => b.status)
            .HasColumnName("status")
            .IsRequired()
            .HasDefaultValue("ny")
            .HasMaxLength(20);
    }
}
