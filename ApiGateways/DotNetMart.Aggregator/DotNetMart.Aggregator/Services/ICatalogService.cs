using DotNetMart.Aggregator.DTOs;

namespace DotNetMart.Aggregator.Services;

public interface ICatalogService
{
    Task<IEnumerable<CatalogDTO>> GetCatalog();
    Task<CatalogDTO> GetCatalog(string id);
    Task<IEnumerable<CatalogDTO>> GetCatalogByCategory(string category);
}
