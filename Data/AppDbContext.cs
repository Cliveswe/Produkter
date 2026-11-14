
using Microsoft.EntityFrameworkCore;
using Produkter.Models;

namespace Produkter.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Kund> Kunder => Set<Kund>();
    public DbSet<Recension> Recensioner => Set<Recension>();
    public DbSet<Kategori> Kategorier => Set<Kategori>();
    public DbSet<ProduktKategori> ProduktKategorier => Set<ProduktKategori>();
    public DbSet<Produkt> Produkter => Set<Produkt>(); 
    public DbSet<Bestallning> Bestallningar => Set<Bestallning>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) => options
        .UseNpgsql(Environment.GetEnvironmentVariable("DATABASE_URL"))
        .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);


    /// <summary>
    /// Configures the customer entity and its database mapping.
    /// </summary>
    /// <param name="modelBuilder">The model being configured.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        // ProduktKategori uses a composite primary key consisting of ProduktId and KategoriId.
        modelBuilder.Entity<ProduktKategori>()
          .HasKey(pk => new
          {
              pk.ProduktId,
              pk.KategoriId
          });


        modelBuilder.Entity<Kund>(entity =>
        {
            entity.ToTable("kund", "public");

            entity.HasKey(e => e.KundId);

            entity.Property(e => e.KundId)
                .HasColumnName("kund_id")
                .UseIdentityAlwaysColumn();

            entity.Property(e => e.Fornamn)
                .HasColumnName("fornamn")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.Efternamn)
                .HasColumnName("efternamn")
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(e => e.Epost)
                .HasColumnName("epost")
                .HasMaxLength(255)
                .IsRequired();

            entity.HasIndex(e => e.Epost)
                .IsUnique();

            entity.Property(e => e.Ort)
                .HasColumnName("ort")
                .HasMaxLength(50);

            entity.Property(e => e.Skapad)
                .HasColumnName("skapad")
                .HasDefaultValueSql("now()")
                .IsRequired();
        });
    }
}
