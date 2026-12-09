namespace eShop.Cart.Domain.Entities;

public class Cart
{
    public string Id { get; set; } = string.Empty;
    public string UserId { get; set; } = string.Empty;
    public List<CartItem> Items { get; set; } = new();
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }

    public decimal TotalPrice => Items.Sum(item => item.UnitPrice * item.Quantity);
}

public class CartItem
{
    public string Id { get; set; } = string.Empty;
    public int CatalogItemId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string PictureUrl { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}
