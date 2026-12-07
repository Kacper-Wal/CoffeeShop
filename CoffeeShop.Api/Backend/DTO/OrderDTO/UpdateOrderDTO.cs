using CoffeeShop.Api.Models;

namespace CoffeeShop.Api.DTOs.OrderDTO;

public record class UpdateOrderDTO
(
    OrderStatus Status
);