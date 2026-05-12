using ShopApi.Application.DTOs;

namespace ShopApi.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllAsync();
    Task<IEnumerable<ProductDto>> GetByCategoryAsync(int categoryId);
    Task<ProductDto?>             GetByIdAsync(int id);
    Task<ProductDto>              CreateAsync(CreateProductDto dto);
    Task<ProductDto?>             UpdateAsync(int id, UpdateProductDto dto);
    Task<bool>                    DeleteAsync(int id);
}
