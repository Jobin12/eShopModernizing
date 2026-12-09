using eShopModernized.Application;
using eShopModernized.Application.Interfaces;
using eShopModernized.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace eShopModernized.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CatalogController : ControllerBase
{
    private readonly ICatalogService _catalogService;

    public CatalogController(ICatalogService catalogService)
    {
        _catalogService = catalogService;
    }

    // GET: api/catalog?pageSize=10&pageIndex=0
    [HttpGet]
    public async Task<ActionResult<PaginatedResult<CatalogItem>>> Get(int pageSize = 10, int pageIndex = 0)
    {
        var result = await _catalogService.GetCatalogItemsPaginated(pageSize, pageIndex);
        return Ok(result);
    }

    // GET: api/catalog/5
    [HttpGet("{id}")]
    public async Task<ActionResult<CatalogItem>> Get(int id)
    {
        var catalogItem = await _catalogService.FindCatalogItem(id);
        if (catalogItem == null)
        {
            return NotFound();
        }
        return Ok(catalogItem);
    }

    // POST: api/catalog
    [HttpPost]
    public async Task<ActionResult<CatalogItem>> Post([FromBody] CatalogItem catalogItem)
    {
        await _catalogService.AddCatalogItem(catalogItem);
        return CreatedAtAction(nameof(Get), new { id = catalogItem.Id }, catalogItem);
    }

    // PUT: api/catalog/5
    [HttpPut("{id}")]
    public async Task<ActionResult> Put(int id, [FromBody] CatalogItem catalogItem)
    {
        if (id != catalogItem.Id)
        {
            return BadRequest();
        }

        await _catalogService.UpdateCatalogItem(catalogItem);
        return NoContent();
    }

    // DELETE: api/catalog/5
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var catalogItem = await _catalogService.FindCatalogItem(id);
        if (catalogItem == null)
        {
            return NotFound();
        }

        await _catalogService.RemoveCatalogItem(catalogItem);
        return NoContent();
    }
}
