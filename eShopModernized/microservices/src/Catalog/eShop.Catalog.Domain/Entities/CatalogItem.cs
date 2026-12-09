namespace eShop.Catalog.Domain.Entities;

public class CatalogItem
{
    public const string DefaultPictureName = "dummy.png";

    public CatalogItem()
    {
        PictureFileName = DefaultPictureName;
    }
    
    public int Id { get; set; }

    public required string Name { get; set; }

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public string PictureFileName { get; set; } = string.Empty;

    public string PictureUri { get; set; } = string.Empty;

    public int CatalogTypeId { get; set; }

    public CatalogType? CatalogType { get; set; }

    public int CatalogBrandId { get; set; }

    public CatalogBrand? CatalogBrand { get; set; }

    public int AvailableStock { get; set; }

    public int RestockThreshold { get; set; }

    public int MaxStockThreshold { get; set; }

    public bool OnReorder { get; set; }
}

public class CatalogBrand
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
}

public class CatalogType
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
}
