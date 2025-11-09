using Microsoft.EntityFrameworkCore;
using Catalog.Api.Entities;

namespace Catalog.Api.Data;

public class CatalogContext : DbContext, ICatalogContext
{
    public CatalogContext(DbContextOptions<CatalogContext> options) : base(options) {}

    public DbSet<Product> Products { get; set; }

    // Optionally seed data in OnModelCreating
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        // Seed data example:
        // modelBuilder.Entity<Product>().HasData(new Product { ... });
    }
}
