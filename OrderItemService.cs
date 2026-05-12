using ShopApi.Application.DTOs;
using ShopApi.Application.Interfaces;
using ShopApi.Domain.Entities;

namespace ShopApi.Application.Services;

public class OrderItemService : IOrderItemService
{
    private readonly IOrderItemRepository _repo;
    private readonly IProductRepository   _productRepo;

    public OrderItemService(IOrderItemRepository repo, IProductRepository productRepo)
    {
        _repo        = repo;
        _productRepo = productRepo;
    }

    public async Task<IEnumerable<OrderItemDto>> GetByOrderAsync(int orderId) =>
        (await _repo.GetByOrderAsync(orderId)).Select(ToDto);

    public async Task<OrderItemDto?> GetByIdAsync(int id)
    {
        var i = await _repo.GetByIdAsync(id);
        return i is null ? null : ToDto(i);
    }

    public async Task<OrderItemDto> CreateAsync(CreateOrderItemDto dto, int orderId)
    {
        var product = await _productRepo.GetByIdAsync(dto.ProductId)
            ?? throw new KeyNotFoundException($"Product {dto.ProductId} not found");

        var entity = new OrderItem
        {
            OrderId   = orderId,
            ProductId = dto.ProductId,
            Quantity  = dto.Quantity,
            UnitPrice = product.Price
        };
        return ToDto(await _repo.CreateAsync(entity));
    }

    public async Task<OrderItemDto?> UpdateAsync(int id, UpdateOrderItemDto dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity is null) return null;
        entity.Quantity = dto.Quantity;
        await _repo.UpdateAsync(entity);
        return ToDto(entity);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);

    private static OrderItemDto ToDto(OrderItem i) =>
        new(i.Id, i.OrderId, i.ProductId, i.Product?.Name ?? "", i.Quantity, i.UnitPrice, i.Quantity * i.UnitPrice);
}
