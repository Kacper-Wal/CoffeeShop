using System.ComponentModel.DataAnnotations;

namespace CoffeeShop.Api.DTOs.UserDTO;

public record class UpdateUserDTO
(
    [Required(ErrorMessage = "Imię jest wymagane")]
    string FirstName,
    [Required(ErrorMessage = "Nazwisko jest wymagane")]
    string LastName,
    [Phone(ErrorMessage = "Podaj poprawny numer telefonu")]
    string? PhoneNumber,
    [MaxLength(50, ErrorMessage = "Podany adres jest za długi")]
    string? Address,
    [MaxLength(20, ErrorMessage = "Podana nazwa miasta jest za długa")]
    string? City,
    [RegularExpression(@"[0-9]{2}-[0-9]{3}", ErrorMessage = "Podaj kocz pocztowy w właściwym formacie 00-000")]
    string? PostalCode
);