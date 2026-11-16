
using Microsoft.EntityFrameworkCore;
using Produkter.Models;

namespace Produkter.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Bestallning> Bestallningar => Set<Bestallning>();
    public DbSet<Bestallningsrad> Bestallningsradar => Set<Bestallningsrad>();
    public DbSet<Kategori> Kategorier => Set<Kategori>();
    public DbSet<Kund> Kunder => Set<Kund>();
    public DbSet<Produkt> Produkter => Set<Produkt>();
    public DbSet<ProduktKategori> ProduktKategorier => Set<ProduktKategori>();
    public DbSet<Recension> Recensioner => Set<Recension>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
