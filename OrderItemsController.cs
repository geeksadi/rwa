using Microsoft.AspNetCore.Mvc;
using ShopApi.Application.DTOs;
using ShopApi.Application.Interfaces;

namespace ShopApi.WebApi.Controllers;

[ApiController]
[Route("api/orders/{orderId:int}/items")]
public class OrderItemsController : ControllerBase
{
    private readonly IOrderItemService _service;
    public OrderItemsController(IOrderItemService service) => _service = service;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OrderItemDto>>> GetByOrder(int orderId) =>
        Ok(await _service.GetByOrderAsync(orderId));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderItemDto>> GetById(int orderId, int id)
    {
        var dto = await _service.GetByIdAsync(id);
        return dto is null ? NotFound() : Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<OrderItemDto>> Create(int orderId, [FromBody] CreateOrderItemDto dto)
    {
        var created = await _service.CreateAsync(dto, orderId);
        return CreatedAtAction(nameof(GetById), new { orderId, id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<OrderItemDto>> Update(int orderId, int id, [FromBody] UpdateOrderItemDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int orderId, int id) =>
        await _service.DeleteAsync(id) ? NoContent() : NotFound();
}
