using Microsoft.EntityFrameworkCore;
using ShopApi.Application.Interfaces;
using ShopApi.Domain.Entities;
using ShopApi.Infrastructure.Data;

namespace ShopApi.Infrastructure.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(AppDbContext db) : base(db) { }

    public override async Task<IEnumerable<Product>> GetAllAsync() =>
        await _set.Include(p => p.Category).ToListAsync();

    public async Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId) =>
        await _set.Include(p => p.Category)
                  .Where(p => p.CategoryId == categoryId)
                  .ToListAsync();

    public async Task<Product?> GetWithDetailsAsync(int id) =>
        await _set.Include(p => p.Category)
                  .FirstOrDefaultAsync(p => p.Id == id);
}
