using ShopApi.Application.DTOs;
using ShopApi.Application.Interfaces;
using ShopApi.Domain.Entities;

namespace ShopApi.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo) => _repo = repo;

    public async Task<IEnumerable<ProductDto>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(ToDto);

    public async Task<IEnumerable<ProductDto>> GetByCategoryAsync(int categoryId) =>
        (await _repo.GetByCategoryAsync(categoryId)).Select(ToDto);

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var p = await _repo.GetWithDetailsAsync(id);
        return p is null ? null : ToDto(p);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var entity = new Product
        {
            Name        = dto.Name,
            Description = dto.Description,
            Price       = dto.Price,
            Stock       = dto.Stock,
            CategoryId  = dto.CategoryId
        };
        var created = await _repo.CreateAsync(entity);
        return ToDto((await _repo.GetWithDetailsAsync(created.Id))!);
    }

    public async Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) return null;
        entity.Name        = dto.Name;
        entity.Description = dto.Description;
        entity.Price       = dto.Price;
        entity.Stock       = dto.Stock;
        entity.CategoryId  = dto.CategoryId;
        await _repo.UpdateAsync(entity);
        return ToDto((await _repo.GetWithDetailsAsync(id))!);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);

    private static ProductDto ToDto(Product p) =>
        new(p.Id, p.Name, p.Description, p.Price, p.Stock, p.CategoryId, p.Category?.Name ?? "", p.CreatedAt);
}
