using eShop.Ordering.Domain.Entities;

namespace eShop.Ordering.Domain.Interfaces;

public interface IOrderingRepository
{
    Task<IEnumerable<Order>> GetOrdersByUser(string userId, int pageSize, int pageIndex);
    Task<Order?> GetOrder(string orderId);
    Task<Order> CreateOrder(Order order);
    Task UpdateOrder(Order order);
    Task RemoveOrder(string orderId);
    Task<IEnumerable<OrderStatus>> GetOrderStatuses();
}
