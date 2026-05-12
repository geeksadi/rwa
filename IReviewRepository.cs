using ShopApi.Domain.Entities;

namespace ShopApi.Application.Interfaces;

public interface IReviewRepository : IRepository<Review>
{
    Task<IEnumerable<Review>> GetByProductAsync(int productId);
}
