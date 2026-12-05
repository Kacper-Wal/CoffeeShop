namespace CoffeeShop.Api.DTOs.ProductDTO;

public record class UpdateProductDTO
(
    string Name,
    string Description,
    decimal Price,
    string? ImageUrl,
    int StockQuantity,
    bool IsAvailable
);