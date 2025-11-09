using Catalog.Api.Data;
using Catalog.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Repositories;

public class ProductRepository(ICatalogContext _catalogContext) : IProductRepository
{
    public async Task<IEnumerable<Product>> GetAll()
    {
        return await _catalogContext.Products.ToListAsync();
    }
    public async Task<Product?> GetById(Guid id)
    {
        return await _catalogContext.Products.FindAsync(id);
    }
    public async Task<Product?> GetByName(string name)
    {
        return await _catalogContext.Products.FirstOrDefaultAsync(x => x.Name == name);
    }
    public async Task<IEnumerable<Product>> GetByCategory(string category)
    {
        return await _catalogContext.Products.Where(x => x.Category == category).ToListAsync();
    }
    public async Task Create(Product product)
    {
        await _catalogContext.Products.AddAsync(product);
        await (_catalogContext as DbContext)!.SaveChangesAsync();
    }
    public async Task<bool> Update(Product product)
    {
        _catalogContext.Products.Update(product);
        return await (_catalogContext as DbContext)!.SaveChangesAsync() > 0;
    }
    public async Task<bool> Delete(Guid id)
    {
        var product = await _catalogContext.Products.FindAsync(id);
        if (product == null) return false;
        _catalogContext.Products.Remove(product);
        return await (_catalogContext as DbContext)!.SaveChangesAsync() > 0;
    }
}
