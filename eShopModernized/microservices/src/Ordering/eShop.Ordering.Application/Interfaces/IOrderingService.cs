namespace eShop.Ordering.Application.Interfaces;

public interface IOrderingService
{
    Task<PaginatedResult<Order>> GetOrdersByUser(string userId, int pageSize, int pageIndex);
    Task<Order?> GetOrder(string orderId);
    Task<Order> CreateOrder(Order order);
    Task UpdateOrder(Order order);
    Task RemoveOrder(string orderId);
    Task<IEnumerable<OrderStatus>> GetOrderStatuses();
}
