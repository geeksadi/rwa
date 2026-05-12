using ShopApi.Domain.Entities;

namespace ShopApi.Application.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetByCategoryAsync(int categoryId);
    Task<Product?>             GetWithDetailsAsync(int id);
}
