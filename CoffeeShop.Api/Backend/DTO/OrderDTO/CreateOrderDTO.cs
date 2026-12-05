namespace CoffeeShop.Api.DTOs.OrderDTO;

public record class CreateOrderDTO
(
    string RecipientFirstName,
    string RecipientLastName,
    string RecipientPhoneNumber,
    string ShippingAddress,
    string ShippingCity,
    string ShippingPostalCode,
    string PaymentMethod
);