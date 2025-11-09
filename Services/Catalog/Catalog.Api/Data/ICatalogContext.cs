using Catalog.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Data;

public interface ICatalogContext
{
    DbSet<Product> Products { get; }
}
