using eShop.Ordering.Domain.Entities;

namespace eShop.Ordering.Application;

public class PaginatedResult<Order>
{
    public IEnumerable<Order> Data { get; set; } = Enumerable.Empty<Order>();
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages { get; set; }
}
