namespace ShopApi.Domain.Entities;

public enum OrderStatus
{
    Pending,
    Confirmed,
    Shipped,
    Delivered,
    Cancelled
}

public class Order
{
    public int         Id          { get; set; }
    public int         CustomerId  { get; set; }
    public DateTime    CreatedAt   { get; set; } = DateTime.UtcNow;
    public OrderStatus Status      { get; set; } = OrderStatus.Pending;
    public string      Address     { get; set; } = string.Empty;
    public decimal     TotalAmount { get; set; }

    public Customer               Customer   { get; set; } = null!;
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
