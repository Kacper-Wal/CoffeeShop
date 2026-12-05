namespace CoffeeShop.Api.DTOs.CartDTO;

public record class CreateCartDTO
(
    int ProductId,
    int Quantity
);