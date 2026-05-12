using ShopApi.Application.DTOs;
using ShopApi.Application.Interfaces;
using ShopApi.Domain.Entities;

namespace ShopApi.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repo;

    public CustomerService(ICustomerRepository repo) => _repo = repo;

    public async Task<IEnumerable<CustomerDto>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(ToDto);

    public async Task<CustomerDto?> GetByIdAsync(int id)
    {
        var c = await _repo.GetByIdAsync(id);
        return c is null ? null : ToDto(c);
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto)
    {
        var entity = new Customer
        {
            FirstName = dto.FirstName,
            LastName  = dto.LastName,
            Email     = dto.Email,
            Phone     = dto.Phone,
            Address   = dto.Address
        };
        return ToDto(await _repo.CreateAsync(entity));
    }

    public async Task<CustomerDto?> UpdateAsync(int id, UpdateCustomerDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) return null;
        entity.FirstName = dto.FirstName;
        entity.LastName  = dto.LastName;
        entity.Email     = dto.Email;
        entity.Phone     = dto.Phone;
        entity.Address   = dto.Address;
        await _repo.UpdateAsync(entity);
        return ToDto(entity);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);

    private static CustomerDto ToDto(Customer c) =>
        new(c.Id, c.FirstName, c.LastName, c.Email, c.Phone, c.Address, c.CreatedAt);
}
