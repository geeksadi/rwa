using ShopApi.Application.DTOs;
using ShopApi.Application.Interfaces;
using ShopApi.Domain.Entities;

namespace ShopApi.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IReviewRepository _repo;

    public ReviewService(IReviewRepository repo) => _repo = repo;

    public async Task<IEnumerable<ReviewDto>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(ToDto);

    public async Task<IEnumerable<ReviewDto>> GetByProductAsync(int productId) =>
        (await _repo.GetByProductAsync(productId)).Select(ToDto);

    public async Task<ReviewDto?> GetByIdAsync(int id)
    {
        var r = await _repo.GetByIdAsync(id);
        return r is null ? null : ToDto(r);
    }

    public async Task<ReviewDto> CreateAsync(CreateReviewDto dto)
    {
        var entity = new Review
        {
            ProductId  = dto.ProductId,
            CustomerId = dto.CustomerId,
            Rating     = dto.Rating,
            Comment    = dto.Comment
        };
        return ToDto(await _repo.CreateAsync(entity));
    }

    public async Task<ReviewDto?> UpdateAsync(int id, UpdateReviewDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) return null;
        entity.Rating  = dto.Rating;
        entity.Comment = dto.Comment;
        await _repo.UpdateAsync(entity);
        return ToDto(entity);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);

    private static ReviewDto ToDto(Review r) => new(
        r.Id, r.ProductId, r.Product?.Name ?? "",
        r.CustomerId,
        r.Customer is null ? "" : $"{r.Customer.FirstName} {r.Customer.LastName}",
        r.Rating, r.Comment, r.CreatedAt);
}
