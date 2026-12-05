namespace CoffeeShop.Api.DTOs.CartDTO;

public record class CartDTO
(
    int Id,
    int ProductId,
    string ProductName,
    string? ImageUrl,
    decimal UnitPrice,
    int Quantity
);