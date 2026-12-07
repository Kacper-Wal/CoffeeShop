using System.ComponentModel.DataAnnotations;
using CoffeeShop.Api.Models;

namespace CoffeeShop.Api.DTOs.OrderDTO;

public record class UpdateOrderDTO
(
    [Required(ErrorMessage = "Status zamówienia jest wymagany")]
    [EnumDataType(typeof(OrderStatus), ErrorMessage = "Podaj poprawny status zamówienia")]
    OrderStatus Status
);