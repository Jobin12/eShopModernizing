namespace eShop.Common.Contracts.Commands;

public record AddCatalogItemCommand(
    string Name,
    string Description,
    decimal Price,
    int CatalogTypeId,
    int CatalogBrandId,
    int AvailableStock,
    int RestockThreshold,
    int MaxStockThreshold,
    string PictureFileName = "dummy.png") : ICommand;

public record UpdateCatalogItemCommand(
    int Id,
    string Name,
    string Description,
    decimal Price,
    int CatalogTypeId,
    int CatalogBrandId,
    int AvailableStock,
    int RestockThreshold,
    int MaxStockThreshold,
    string PictureFileName) : ICommand;

public record RemoveCatalogItemCommand(int Id) : ICommand;

public interface ICommand
{
}
