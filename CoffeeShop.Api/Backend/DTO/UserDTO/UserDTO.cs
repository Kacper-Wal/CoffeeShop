using CoffeeShop.Api.Models;

namespace CoffeeShop.Api.DTOs.UserDTO;

public record class UserDTO
(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    UserRole Role,
    bool IsActive,
    string? PhoneNumber,
    string? AddressLine,
    string? City,
    string? PostalCode,
    string CountryCode
);