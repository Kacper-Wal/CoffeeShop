using System.ComponentModel.DataAnnotations;

namespace CoffeeShop.Api.DTOs.UserDTO;

public record class CreateUserDTO
(
    [Required(ErrorMessage = "Imię jest wymagane")]
    string FirstName,
    [Required(ErrorMessage = "Nazwisko jest wymagane")]
    string LastName,
    [Required(ErrorMessage = "Adres e-mail jest wymagane")]
    [EmailAddress(ErrorMessage = "Podany adres e-mail jest nieprawidłowy")]
    string Email,
    [Required(ErrorMessage = "hasło jest wymagane")]
    string Password
);