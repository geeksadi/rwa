namespace ShopApi.Application.DTOs;

public record CustomerDto(int Id, string FirstName, string LastName, string Email, string Phone, string Address, DateTime CreatedAt);
public record CreateCustomerDto(string FirstName, string LastName, string Email, string Phone, string Address);
public record UpdateCustomerDto(string FirstName, string LastName, string Email, string Phone, string Address);

public record CategoryDto(int Id, string Name, string Description);
public record CreateCategoryDto(string Name, string Description);
public record UpdateCategoryDto(string Name, string Description);

public record ProductDto(int Id, string Name, string Description, decimal Price, int Stock, int CategoryId, string CategoryName, DateTime CreatedAt);
public record CreateProductDto(string Name, string Description, decimal Price, int Stock, int CategoryId);
public record UpdateProductDto(string Name, string Description, decimal Price, int Stock, int CategoryId);

public record OrderDto(int Id, int CustomerId, string CustomerName, DateTime CreatedAt, string Status, string Address, decimal TotalAmount, List<OrderItemDto> Items);
public record CreateOrderDto(int CustomerId, string Address, List<CreateOrderItemDto> Items);
public record UpdateOrderDto(string Address, string Status);

public record OrderItemDto(int Id, int OrderId, int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal Subtotal);
public record CreateOrderItemDto(int ProductId, int Quantity);
public record UpdateOrderItemDto(int Quantity);

public record ReviewDto(int Id, int ProductId, string ProductName, int CustomerId, string CustomerName, int Rating, string Comment, DateTime CreatedAt);
public record CreateReviewDto(int ProductId, int CustomerId, int Rating, string Comment);
public record UpdateReviewDto(int Rating, string Comment);
