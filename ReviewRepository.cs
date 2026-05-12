using Microsoft.EntityFrameworkCore;
using ShopApi.Application.Interfaces;
using ShopApi.Domain.Entities;
using ShopApi.Infrastructure.Data;

namespace ShopApi.Infrastructure.Repositories;

public class ReviewRepository : Repository<Review>, IReviewRepository
{
    public ReviewRepository(AppDbContext db) : base(db) { }

    public override async Task<IEnumerable<Review>> GetAllAsync() =>
        await _set.Include(r => r.Product)
                  .Include(r => r.Customer)
                  .ToListAsync();

    public async Task<IEnumerable<Review>> GetByProductAsync(int productId) =>
        await _set.Include(r => r.Customer)
                  .Where(r => r.ProductId == productId)
                  .ToListAsync();
}
