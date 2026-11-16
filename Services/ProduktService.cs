using Microsoft.EntityFrameworkCore;
using NHibernate.Id.Insert;
using Produkter.Data;
using Produkter.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Produkter.Services;

public class ProduktService(AppDbContext db)
{
    public async Task<List<Produkt>> GetKompanjProdukterAsync()
    {
    Console.WriteLine("ProduktService initialized.");
        //Find the category ID for "kampanj"
        int kanpanjId = await db.Kategorier
            .Where(k => k.Namn == "Kampanj")
            .Select(k => k.KategoriId)
            .SingleAsync();

        // Fetch products that belong to the "kampanj" category, including their reviews
        List<Produkt> kampanjProdukter = await db.Produkter
            .AsNoTracking()
            .Where(p => db.ProduktKategorier.Any(pk => 
                pk.ProduktId == p.ProduktId && 
                pk.KategoriId == kanpanjId
            ))
            .Include(p => p.Recensioner)
            .ToListAsync();
        
        return kampanjProdukter;
    }


    public async Task AddProduktToKanpanjAsync(int produktId)
    {
        /**
         * TODO: Start a database transaction.
         * TODO: Reduce the selected product's price by 20%.
         * TODO: Add the product to the Kampanj category.
         * TODO: Save the category relationship.
         * TODO: Commit the transaction.
         */

        // Find the category ID for "kampanj"
        int kampanjId = await db.Kategorier
            .Where(k => k.Namn == "Kampanj")
            .Select(k => k.KategoriId)
            .SingleAsync();
        // Check if the product is already in the "kampanj" category
        bool isAlreadyInKampanj = await db.ProduktKategorier
            .AnyAsync(pk => pk.ProduktId == produktId && pk.KategoriId == kampanjId);
        if (!isAlreadyInKampanj)
        {
            // Add the product to the "kampanj" category
            var produktKategori = new ProduktKategori
            {
                ProduktId = produktId,
                KategoriId = kampanjId
            };
            db.ProduktKategorier.Add(produktKategori);
            await db.SaveChangesAsync();
        }
    }
}
