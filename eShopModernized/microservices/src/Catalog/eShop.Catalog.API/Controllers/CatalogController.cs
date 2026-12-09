using eShop.Catalog.Application.Interfaces;
using eShop.Catalog.Application.Services;
using eShop.Catalog.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace eShop.Catalog.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public CatalogController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    [HttpGet]
    [Route("{id:int}")]
    public async Task<ActionResult<CatalogItem>> Get(int id)
    {
        var item = await _catalogService.FindCatalogItem(id);
        
        if (item == null)
            return NotFound();
            
        return item;
    }

    [HttpGet]
    [Route("brands")]
    public async Task<ActionResult<IEnumerable<CatalogBrand>>> GetBrands()
    {
        var brands = await _catalogService.GetCatalogBrands();
        return Ok(brands);
    }

    [HttpGet]
    [Route("types")]
    public async Task<ActionResult<IEnumerable<CatalogType>>> GetTypes()
    {
        var types = await _catalogService.GetCatalogTypes();
        return Ok(types);
    }

    [HttpGet("items")]
    public async Task<ActionResult<PaginatedResult<CatalogItem>>> Get([FromQuery] int pageSize = 10, [FromQuery] int pageIndex = 0)
    {
        var items = await _catalogService.GetCatalogItemsPaginated(pageSize, pageIndex);
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<CatalogItem>> Post([FromBody] CatalogItem catalogItem)
    {
        await _catalogService.AddCatalogItem(catalogItem);
        return CreatedAtAction(nameof(Get), new { id = catalogItem.Id }, catalogItem);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] CatalogItem catalogItem)
    {
        if (id != catalogItem.Id)
            return BadRequest();
            
        await _catalogService.UpdateCatalogItem(catalogItem);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var catalogItem = await _catalogService.FindCatalogItem(id);
        if (catalogItem == null)
            return NotFound();
            
        await _catalogService.RemoveCatalogItem(catalogItem);
        return NoContent();
    }
}
