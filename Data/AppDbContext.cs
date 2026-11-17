using Microsoft.EntityFrameworkCore;
using Produkter.Models;

namespace Produkter.Data;

/// <summary>
/// Provides access to the application’s products, categories, customers, orders, and reviews.
/// </summary>
/// <param name="options">The options used to configure this context.</param>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Bestallning> Bestallningar => Set<Bestallning>();
    public DbSet<Bestallningsrad> Bestallningsradar => Set<Bestallningsrad>();
    public DbSet<Kategori> Kategorier => Set<Kategori>();
    public DbSet<Kund> Kunder => Set<Kund>();
    public DbSet<Produkt> Produkter => Set<Produkt>();
    public DbSet<ProduktKategori> ProduktKategorier => Set<ProduktKategori>();
    public DbSet<Recension> Recensioner => Set<Recension>();

    /// <summary>
    /// Configures the model by applying configurations from the assembly containing <see cref="AppDbContext"/>.
    /// </summary>
    /// <param name="modelBuilder">The builder used to configure the model.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
