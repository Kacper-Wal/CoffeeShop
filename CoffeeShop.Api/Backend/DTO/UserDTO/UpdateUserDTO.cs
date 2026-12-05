namespace CoffeeShop.Api.DTOs.UserDTO;

public record class UpdateUserDTO
(
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string? AddressLine,
    string? City,
    string? PostalCode
);