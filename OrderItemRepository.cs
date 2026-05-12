using Microsoft.EntityFrameworkCore;
using ShopApi.Application.Interfaces;
using ShopApi.Domain.Entities;
using ShopApi.Infrastructure.Data;

namespace ShopApi.Infrastructure.Repositories;

public class OrderItemRepository : Repository<OrderItem>, IOrderItemRepository
{
    public OrderItemRepository(AppDbContext db) : base(db) { }

    public async Task<IEnumerable<OrderItem>> GetByOrderAsync(int orderId) =>
        await _set.Include(i => i.Product)
                  .Where(i => i.OrderId == orderId)
                  .ToListAsync();
}
