using eShop.Ordering.Domain.Entities;
using eShop.Ordering.Domain.Interfaces;
using eShop.Ordering.Infrastructure.Data;

namespace eShop.Ordering.Infrastructure.Repositories;

public class OrderingRepository : IOrderingRepository
{
    private readonly OrderingDBContext _context;

    public OrderingRepository(OrderingDBContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Order>> GetOrdersByUser(string userId, int pageSize, int pageIndex)
    {
        return await _context.Orders
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.OrderDate)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Order?> GetOrder(string orderId)
    {
        return await _context.Orders.FindAsync(orderId);
    }

    public async Task<Order> CreateOrder(Order order)
    {
        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task UpdateOrder(Order order)
    {
        _context.Orders.Update(order);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveOrder(string orderId)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order != null)
        {
            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<IEnumerable<OrderStatus>> GetOrderStatuses()
    {
        return Enum.GetValues<OrderStatus>();
    }
}
