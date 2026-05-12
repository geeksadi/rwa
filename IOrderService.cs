using ShopApi.Application.DTOs;

namespace ShopApi.Application.Interfaces;

public interface IOrderService
{
    Task<IEnumerable<OrderDto>> GetAllAsync();
    Task<IEnumerable<OrderDto>> GetByCustomerAsync(int customerId);
    Task<OrderDto?>             GetByIdAsync(int id);
    Task<OrderDto>              CreateAsync(CreateOrderDto dto);
    Task<OrderDto?>             UpdateAsync(int id, UpdateOrderDto dto);
    Task<bool>                  DeleteAsync(int id);
}
