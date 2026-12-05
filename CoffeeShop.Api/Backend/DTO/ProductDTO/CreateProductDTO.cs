namespace CoffeeShop.Api.DTOs.ProductDTO;

public record class CreateProductDTO
(
    string Name,
    string Description,
    decimal Price,
    string? ImageUrl,
    int StockQuantity,
    bool IsAvailable
);