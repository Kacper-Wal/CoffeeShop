namespace CoffeeShop.Api.DTOs.ProductDTO;

public record class ProductDTO
(
    int Id,
    string Name,
    string Description,
    decimal Price,
    string? ImageUrl,
    int StockQuantity,
    bool IsAvailable
);