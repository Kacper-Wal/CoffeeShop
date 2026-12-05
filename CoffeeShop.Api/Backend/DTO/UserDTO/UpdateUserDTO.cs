namespace CoffeeShop.Api.DTOs.UserDTO;

public record class UpdateUserDTO
(
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string? Address,
    string? City,
    string? PostalCode
);