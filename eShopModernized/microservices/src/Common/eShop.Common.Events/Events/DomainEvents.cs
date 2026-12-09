namespace eShop.Common.Events;

public record orderCreatedEvent(
    string OrderId,
    string UserId,
    string UserName,
    List<OrderItem> Items,
    decimal TotalPrice,
    DateTime OrderDate) : DomainEvent;

public record orderPaymentFailedEvent(
    string OrderId,
    string UserId,
    string FailureMessage) : DomainEvent;

public record orderShippedEvent(
    string OrderId,
    string TrackingNumber,
    DateTime ShippedDate) : DomainEvent;

public record CatalogItemAddedEvent(
    int CatalogItemId,
    string Name,
    string Description,
    decimal Price,
    string PictureUrl) : DomainEvent;

public record CatalogItemUpdatedEvent(
    int CatalogItemId,
    string Name,
    string Description,
    decimal Price,
    string PictureUrl) : DomainEvent;

public record CatalogItemRemovedEvent(
    int CatalogItemId) : DomainEvent;

public class DomainEvent
{
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}
