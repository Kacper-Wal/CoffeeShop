using CoffeeShop.Api.Models;
using OrderItemDTO = CoffeeShop.Api.DTOs.OrderedDTO.OrderedDTO;

namespace CoffeeShop.Api.DTOs.OrderDTO;

public record class OrderDTO
(
    int Id,
    string OrderNumber,
    decimal TotalPrice,
    OrderStatus Status,
    string PaymentMethod,
    string RecipientFirstName,
    string RecipientLastName,
    string RecipientPhoneNumber,
    string ShippingAddress,
    string ShippingCity,
    string ShippingPostalCode,
    string ShippingCountry,
    List<OrderItemDTO> Items
);