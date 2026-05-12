using Microsoft.EntityFrameworkCore;
using ShopApi.Application.Interfaces;
using ShopApi.Domain.Entities;
using ShopApi.Infrastructure.Data;

namespace ShopApi.Infrastructure.Repositories;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext db) : base(db) { }

    public override async Task<IEnumerable<Order>> GetAllAsync() =>
        await _set.Include(o => o.Customer)
                  .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                  .ToListAsync();

    public async Task<Order?> GetWithItemsAsync(int id) =>
        await _set.Include(o => o.Customer)
                  .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                  .FirstOrDefaultAsync(o => o.Id == id);

    public async Task<IEnumerable<Order>> GetByCustomerAsync(int customerId) =>
        await _set.Include(o => o.Customer)
                  .Include(o => o.OrderItems).ThenInclude(i => i.Product)
                  .Where(o => o.CustomerId == customerId)
                  .ToListAsync();
}
