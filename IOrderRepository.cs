using ShopApi.Domain.Entities;

namespace ShopApi.Application.Interfaces;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?>             GetWithItemsAsync(int id);
    Task<IEnumerable<Order>> GetByCustomerAsync(int customerId);
}
