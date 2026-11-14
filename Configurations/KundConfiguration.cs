using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Produkter.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Produkter.Configurations;

public class KundConfiguration : IEntityTypeConfiguration<Kund>
{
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
            .HasMaxLength(100);
        builder.Property(k => k.Skapad)
            .HasColumnName("skapad")
            .HasColumnType("timestamp with time zone")
            .HasDefaultValueSql("now()")
            .IsRequired();
    }
}
