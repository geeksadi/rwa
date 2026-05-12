using ShopApi.Application.DTOs;
using ShopApi.Application.Interfaces;
using ShopApi.Domain.Entities;

namespace ShopApi.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repo;

    public CategoryService(ICategoryRepository repo) => _repo = repo;

    public async Task<IEnumerable<CategoryDto>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(ToDto);

    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var c = await _repo.GetByIdAsync(id);
        return c is null ? null : ToDto(c);
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
    {
        var entity = new Category { Name = dto.Name, Description = dto.Description };
        return ToDto(await _repo.CreateAsync(entity));
    }

    public async Task<CategoryDto?> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) return null;
        entity.Name        = dto.Name;
        entity.Description = dto.Description;
        await _repo.UpdateAsync(entity);
        return ToDto(entity);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);

    private static CategoryDto ToDto(Category c) => new(c.Id, c.Name, c.Description);
}
