using System.ComponentModel.DataAnnotations;

namespace CoffeeShop.Api.DTOs.OrderDTO;

public record class CreateOrderDTO
(
    [Required(ErrorMessage ="Imię jest wymagane")]
    string RecipientFirstName,
    [Required(ErrorMessage = "Nazwisko jest wymagane")]
    string RecipientLastName,
    [Required(ErrorMessage = "Numer telefonu jest wymagany")]
    [Phone(ErrorMessage = "Numer telefonu jest niepoprawny")]
    string RecipientPhoneNumber,
    [Required(ErrorMessage = "Adres dostawy jest wymagany")]
    string ShippingAddress,
    [Required(ErrorMessage = "Miasto jest wymagane")]
    string ShippingCity,
    [Required(ErrorMessage = "Kod pocztowy jest wymagany")]
    [RegularExpression(@"[0-9]{2}-[0-9]{3}", ErrorMessage = "Kod pocztowy musi być w formacie 00-000")]
    string ShippingPostalCode,
    [Required(ErrorMessage = "Należy wybrać jedną z metod płatności")]
    string PaymentMethod
);