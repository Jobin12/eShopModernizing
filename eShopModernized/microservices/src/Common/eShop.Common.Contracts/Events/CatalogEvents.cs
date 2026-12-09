namespace eShop.Common.Contracts.Events;

public record CatalogCreatedEvent(
    int Id,
    string Name,
    string Description,
    decimal Price,
    int CatalogTypeId,
    int CatalogBrandId,
    string PictureFileName) : IIntegrationEvent;

public record CatalogUpdatedEvent(
    int Id,
    string Name,
    string Description,
    decimal Price,
    int CatalogTypeId,
    int CatalogBrandId,
    string PictureFileName) : IIntegrationEvent;

public record CatalogRemovedEvent(int Id) : IIntegrationEvent;

public interface IIntegrationEvent
{
    Guid Id { get; } = Guid.NewGuid();
    DateTime OccurredOn { get; } = DateTime.UtcNow;
}
