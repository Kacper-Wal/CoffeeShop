using CoffeeShop.Api.Models;

namespace CoffeeShop.Api.DTOs.OrderDTO;

public record class UpdateOrderStatusDTO
(
    OrderStatus Status
);