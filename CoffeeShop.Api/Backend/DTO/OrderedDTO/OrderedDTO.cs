namespace CoffeeShop.Api.DTOs.OrderedDTO;

public record class OrderedDTO
(
    int Id,
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice
);