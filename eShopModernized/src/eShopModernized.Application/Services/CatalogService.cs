using eShopModernized.Application;
using eShopModernized.Application.Interfaces;
using eShopModernized.Domain.Entities;
using eShopModernized.Domain.Interfaces;

namespace eShopModernized.Application.Services;

public class CatalogService : ICatalogService
{
    private readonly ICatalogRepository _catalogRepository;

    public CatalogService(ICatalogRepository catalogRepository)
    {
        _catalogRepository = catalogRepository;
    }

    public async Task<PaginatedResult<CatalogItem>> GetCatalogItemsPaginated(int pageSize, int pageIndex)
    {
        var items = await _catalogRepository.GetCatalogItemsPaginated(pageSize, pageIndex);
        var totalCount = await _catalogRepository.GetCatalogItemsPaginated(int.MaxValue, 0);
        
        return new PaginatedResult<CatalogItem>
        {
            Data = items,
            PageIndex = pageIndex,
            PageSize = pageSize,
            TotalCount = totalCount.Count(),
            TotalPages = (int)Math.Ceiling(totalCount.Count() / (double)pageSize)
        };
    }

    public async Task<CatalogItem?> FindCatalogItem(int id)
    {
        return await _catalogRepository.FindCatalogItem(id);
    }

    public async Task<IEnumerable<CatalogBrand>> GetCatalogBrands()
    {
        return await _catalogRepository.GetCatalogBrands();
    }

    public async Task<IEnumerable<CatalogType>> GetCatalogTypes()
    {
        return await _catalogRepository.GetCatalogTypes();
    }

    public async Task AddCatalogItem(CatalogItem catalogItem)
    {
        await _catalogRepository.AddCatalogItem(catalogItem);
    }

    public async Task UpdateCatalogItem(CatalogItem catalogItem)
    {
        await _catalogRepository.UpdateCatalogItem(catalogItem);
    }

    public async Task RemoveCatalogItem(CatalogItem catalogItem)
    {
        await _catalogRepository.RemoveCatalogItem(catalogItem);
    }
}
