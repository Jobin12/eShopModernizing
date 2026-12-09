using eShop.Catalog.Domain.Entities;
using eShop.Catalog.Domain.Interfaces;
using eShop.Catalog.Infrastructure.Data;

namespace eShop.Catalog.Infrastructure.Repositories;

public class CatalogRepository : ICatalogRepository
{
    private readonly CatalogDBContext _context;

    public CatalogRepository(CatalogDBContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CatalogItem>> GetCatalogItemsPaginated(int pageSize, int pageIndex)
    {
        return await _context.CatalogItems
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<CatalogItem?> FindCatalogItem(int id)
    {
        return await _context.CatalogItems.FindAsync(id);
    }

    public async Task<IEnumerable<CatalogBrand>> GetCatalogBrands()
    {
        return await _context.CatalogBrands.ToListAsync();
    }

    public async Task<IEnumerable<CatalogType>> GetCatalogTypes()
    {
        return await _context.CatalogTypes.ToListAsync();
    }

    public async Task AddCatalogItem(CatalogItem catalogItem)
    {
        await _context.CatalogItems.AddAsync(catalogItem);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateCatalogItem(CatalogItem catalogItem)
    {
        _context.CatalogItems.Update(catalogItem);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveCatalogItem(CatalogItem catalogItem)
    {
        _context.CatalogItems.Remove(catalogItem);
        await _context.SaveChangesAsync();
    }
}
