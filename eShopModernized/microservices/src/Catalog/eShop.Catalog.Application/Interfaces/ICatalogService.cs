using eShop.Catalog.Domain.Entities;

namespace eShop.Catalog.Application.Interfaces;

public interface ICatalogService
{
    Task<PaginatedResult<CatalogItem>> GetCatalogItemsPaginated(int pageSize, int pageIndex);
    Task<CatalogItem?> FindCatalogItem(int id);
    Task<IEnumerable<CatalogBrand>> GetCatalogBrands();
    Task<IEnumerable<CatalogType>> GetCatalogTypes();
    Task AddCatalogItem(CatalogItem catalogItem);
    Task UpdateCatalogItem(CatalogItem catalogItem);
    Task RemoveCatalogItem(CatalogItem catalogItem);
}
