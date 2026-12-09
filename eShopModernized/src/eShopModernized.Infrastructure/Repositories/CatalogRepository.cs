using eShopModernized.Domain.Entities;
using eShopModernized.Domain.Interfaces;
using eShopModernized.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace eShopModernized.Infrastructure.Repositories;

public class CatalogRepository : ICatalogRepository
{
    private readonly CatalogDBContext _context;

    public CatalogRepository(CatalogDBContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CatalogItem>> GetCatalogItemsPaginated(int pageSize, int pageIndex)
    {
        var totalItems = await _context.CatalogItems.CountAsync();
        var items = await _context.CatalogItems
            .Include(c => c.CatalogType)
            .Include(c => c.CatalogBrand)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync();

        foreach (var item in items)
        {
            item.PictureUri = $"/Pics/{item.Id}.png";
        }

        return items;
    }

    public async Task<CatalogItem?> FindCatalogItem(int id)
    {
        var item = await _context.CatalogItems
            .Include(c => c.CatalogType)
            .Include(c => c.CatalogBrand)
            .FirstOrDefaultAsync(c => c.Id == id);

        if (item != null)
        {
            item.PictureUri = $"/Pics/{item.Id}.png";
        }

        return item;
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
