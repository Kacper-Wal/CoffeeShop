namespace CoffeeShop.Api.DTOs.OrderDTO;

public record class CreateOrderDTO
(
    string RecipientFirstName,
    string RecipientLastName,
    string RecipientPhoneNumber,
    string ShippingAddressLine,
    string ShippingCity,
    string ShippingPostalCode,
    string PaymentMethod
);