using ShopApi.Domain.Entities;

namespace ShopApi.Application.Interfaces;

public interface IOrderItemRepository : IRepository<OrderItem>
{
    Task<IEnumerable<OrderItem>> GetByOrderAsync(int orderId);
}
