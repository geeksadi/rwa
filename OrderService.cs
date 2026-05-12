using ShopApi.Application.DTOs;
using ShopApi.Application.Interfaces;
using ShopApi.Domain.Entities;

namespace ShopApi.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository   _repo;
    private readonly IProductRepository _productRepo;

    public OrderService(IOrderRepository repo, IProductRepository productRepo)
    {
        _repo        = repo;
        _productRepo = productRepo;
    }

    public async Task<IEnumerable<OrderDto>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(ToDto);

    public async Task<IEnumerable<OrderDto>> GetByCustomerAsync(int customerId) =>
        (await _repo.GetByCustomerAsync(customerId)).Select(ToDto);

    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        var o = await _repo.GetWithItemsAsync(id);
        return o is null ? null : ToDto(o);
    }

    public async Task<OrderDto> CreateAsync(CreateOrderDto dto)
    {
        var items  = new List<OrderItem>();
        decimal total = 0;

        foreach (var item in dto.Items)
        {
            var product = await _productRepo.GetByIdAsync(item.ProductId)
                ?? throw new KeyNotFoundException($"Product {item.ProductId} not found");

            items.Add(new OrderItem
            {
                ProductId = item.ProductId,
                Quantity  = item.Quantity,
                UnitPrice = product.Price
            });
            total += product.Price * item.Quantity;
        }

        var order = new Order
        {
            CustomerId  = dto.CustomerId,
            Address     = dto.Address,
            TotalAmount = total,
            OrderItems  = items
        };

        var created = await _repo.CreateAsync(order);
        return ToDto((await _repo.GetWithItemsAsync(created.Id))!);
    }

    public async Task<OrderDto?> UpdateAsync(int id, UpdateOrderDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) return null;
        entity.Address = dto.Address;
        if (Enum.TryParse<OrderStatus>(dto.Status, out var status))
            entity.Status = status;
        await _repo.UpdateAsync(entity);
        return ToDto((await _repo.GetWithItemsAsync(id))!);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);

    private static OrderDto ToDto(Order o) => new(
        o.Id,
        o.CustomerId,
        o.Customer is null ? "" : $"{o.Customer.FirstName} {o.Customer.LastName}",
        o.CreatedAt,
        o.Status.ToString(),
        o.Address,
        o.TotalAmount,
        o.OrderItems.Select(i => new OrderItemDto(
            i.Id, i.OrderId, i.ProductId,
            i.Product?.Name ?? "",
            i.Quantity, i.UnitPrice,
            i.Quantity * i.UnitPrice)).ToList());
}
