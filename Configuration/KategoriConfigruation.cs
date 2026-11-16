using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Produkter.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Produkter.Configurations;

public class KategoriConfiguration : IEntityTypeConfiguration<Kategori>
{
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
