using ShopApi.Application.DTOs;

namespace ShopApi.Application.Interfaces;

public interface IReviewService
{
    Task<IEnumerable<ReviewDto>> GetAllAsync();
    Task<IEnumerable<ReviewDto>> GetByProductAsync(int productId);
    Task<ReviewDto?>             GetByIdAsync(int id);
    Task<ReviewDto>              CreateAsync(CreateReviewDto dto);
    Task<ReviewDto?>             UpdateAsync(int id, UpdateReviewDto dto);
    Task<bool>                   DeleteAsync(int id);
}
