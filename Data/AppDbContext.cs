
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

    //public DbSet<Bestallning> Bestallningar => Set<Bestallning>();
    //public DbSet<Bestallningsrad> Bestallningsradar => Set<Bestallningsrad>();

    protected override void OnConfiguring(DbContextOptionsBuilder options) => options
        .UseNpgsql(Environment.GetEnvironmentVariable("DATABASE_URL"))
        .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information);


    /// <summary>
    /// Configures the customer entity and its database mapping.
    /// </summary>
    /// <param name="modelBuilder">The model being configured.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
